using System.Text;
using System.Text.Encodings.Web;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace WebApplication1.Services;

public interface IAppEmailSender
{
    bool IsConfigured { get; }
    Task SendAsync(string address, string subject, string htmlBody, string textBody);
}

public sealed class GmailApiEmailSender(HttpClient httpClient, IConfiguration configuration) : IAppEmailSender
{
    private readonly string _clientId = configuration["GMAIL_CLIENT_ID"]?.Trim() ?? "";
    private readonly string _clientSecret = configuration["GMAIL_CLIENT_SECRET"]?.Trim() ?? "";
    private readonly string _refreshToken = configuration["GMAIL_REFRESH_TOKEN"]?.Trim() ?? "";
    private readonly string _fromAddress = configuration["GMAIL_SENDER_ADDRESS"]?.Trim() ?? "";
    private readonly string _fromName = configuration["EMAIL_FROM_NAME"]?.Trim() ?? "Детско здраве";

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(_clientId) &&
        !string.IsNullOrWhiteSpace(_clientSecret) &&
        !string.IsNullOrWhiteSpace(_refreshToken) &&
        !string.IsNullOrWhiteSpace(_fromAddress);

    public async Task SendAsync(string address, string subject, string htmlBody, string textBody)
    {
        if (!IsConfigured)
            throw new InvalidOperationException("Настройките за изпращане на имейли не са попълнени.");

        var accessToken = await GetAccessTokenAsync();
        var encodedMessage = CreateRawMessage(address, subject, htmlBody, textBody);

        using var request = new HttpRequestMessage(HttpMethod.Post, "https://gmail.googleapis.com/gmail/v1/users/me/messages/send");
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        request.Content = JsonContent.Create(new { raw = encodedMessage });

        using var response = await httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException("Gmail не прие имейла за потвърждение. Проверете OAuth настройките и разрешението gmail.send.");
        }
    }

    private async Task<string> GetAccessTokenAsync()
    {
        using var response = await httpClient.PostAsync(
            "https://oauth2.googleapis.com/token",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["client_id"] = _clientId,
                ["client_secret"] = _clientSecret,
                ["refresh_token"] = _refreshToken,
                ["grant_type"] = "refresh_token"
            }));

        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException("Google OAuth не успя да издаде токен за изпращане на имейл.");

        using var tokenResponse = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return tokenResponse.RootElement.GetProperty("access_token").GetString()
            ?? throw new InvalidOperationException("Google OAuth върна празен токен за достъп.");
    }

    private string CreateRawMessage(string recipient, string subject, string htmlBody, string textBody)
    {
        var boundary = $"alt_{Guid.NewGuid():N}";
        var encodedName = Convert.ToBase64String(Encoding.UTF8.GetBytes(_fromName));
        var encodedSubject = Convert.ToBase64String(Encoding.UTF8.GetBytes(subject));
        var mime = new StringBuilder()
            .Append("From: =?UTF-8?B?").Append(encodedName).Append("?= <").Append(_fromAddress).Append(">\r\n")
            .Append("To: ").Append(recipient).Append("\r\n")
            .Append("Subject: =?UTF-8?B?").Append(encodedSubject).Append("?=\r\n")
            .Append("MIME-Version: 1.0\r\n")
            .Append("Content-Type: multipart/alternative; boundary=\"").Append(boundary).Append("\"\r\n\r\n")
            .Append("--").Append(boundary).Append("\r\nContent-Type: text/plain; charset=UTF-8\r\nContent-Transfer-Encoding: base64\r\n\r\n")
            .Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(textBody))).Append("\r\n")
            .Append("--").Append(boundary).Append("\r\nContent-Type: text/html; charset=UTF-8\r\nContent-Transfer-Encoding: base64\r\n\r\n")
            .Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(htmlBody))).Append("\r\n")
            .Append("--").Append(boundary).Append("--");

        return Convert.ToBase64String(Encoding.UTF8.GetBytes(mime.ToString()))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }
}

public sealed class AccountEmailConfirmationService(
    UserManager<IdentityUser> userManager,
    IAppEmailSender emailSender,
    IConfiguration configuration)
{
    private readonly string _publicAppUrl =
        (configuration["PUBLIC_APP_URL"] ?? "http://localhost:5173").TrimEnd('/');

    public bool IsConfigured => emailSender.IsConfigured;

    public async Task SendConfirmationAsync(IdentityUser user, string? displayName = null)
    {
        if (string.IsNullOrWhiteSpace(user.Email))
            throw new InvalidOperationException("Профилът няма имейл адрес.");

        var identityToken = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(identityToken));
        var link = QueryHelpers.AddQueryString(_publicAppUrl, new Dictionary<string, string?>
        {
            ["emailConfirmation"] = "1",
            ["userId"] = user.Id,
            ["code"] = code
        });

        var safeName = HtmlEncoder.Default.Encode(string.IsNullOrWhiteSpace(displayName) ? "" : $" {displayName.Trim()}");
        var safeLink = HtmlEncoder.Default.Encode(link);
        var subject = "Потвърдете имейл адреса си — Детско здраве";
        var html = $"<p>Здравейте{safeName},</p><p>За да активирате профила си в „Детско здраве“, потвърдете имейл адреса си чрез бутона:</p><p><a href=\"{safeLink}\" style=\"display:inline-block;padding:12px 20px;background:#a2525f;color:#fff;text-decoration:none;border-radius:8px\">Потвърди имейла</a></p><p>Ако не сте очаквали това съобщение, можете да го игнорирате.</p>";
        var text = $"Здравейте{(string.IsNullOrWhiteSpace(displayName) ? "" : $" {displayName.Trim()}")},\n\nЗа да активирате профила си в „Детско здраве“, отворете този адрес:\n{link}\n\nАко не сте очаквали това съобщение, можете да го игнорирате.";
        await emailSender.SendAsync(user.Email, subject, html, text);
    }
}
