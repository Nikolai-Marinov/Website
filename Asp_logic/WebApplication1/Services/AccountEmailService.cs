using System.Text;
using System.Text.Encodings.Web;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace WebApplication1.Services;

public interface IAppEmailSender
{
    bool IsConfigured { get; }
    Task SendAsync(string address, string subject, string htmlBody, string textBody);
}

public sealed class ResendEmailSender(HttpClient httpClient, IConfiguration configuration) : IAppEmailSender
{
    private readonly string _apiKey = configuration["RESEND_API_KEY"]?.Trim() ?? "";
    private readonly string _fromAddress = configuration["EMAIL_FROM_ADDRESS"]?.Trim() ?? "";
    private readonly string _fromName = configuration["EMAIL_FROM_NAME"]?.Trim() ?? "Детско здраве";

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(_apiKey) &&
        !string.IsNullOrWhiteSpace(_fromAddress);

    public async Task SendAsync(string address, string subject, string htmlBody, string textBody)
    {
        if (!IsConfigured)
            throw new InvalidOperationException("Настройките за изпращане на имейли не са попълнени.");

        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.resend.com/emails");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        request.Content = JsonContent.Create(new
        {
            from = $"{_fromName} <{_fromAddress}>",
            to = new[] { address },
            subject,
            html = htmlBody,
            text = textBody
        });

        using var response = await httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException("Имейлът за потвърждение не беше приет от доставчика.");
        }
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
