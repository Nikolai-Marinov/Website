using System.Text;
using System.Text.Encodings.Web;
using System.Net.Http.Json;
using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace WebApplication1.Services;

public interface IAppEmailSender
{
    bool IsConfigured { get; }
    Task SendAsync(string address, string subject, string htmlBody, string textBody);
}

public sealed class AppsScriptEmailSender(HttpClient httpClient, IConfiguration configuration) : IAppEmailSender
{
    private readonly string _scriptUrl = configuration["EMAIL_SCRIPT_URL"]?.Trim() ?? "";
    private readonly string _scriptSecret = configuration["EMAIL_SCRIPT_SECRET"]?.Trim() ?? "";
    private readonly string _fromName = configuration["EMAIL_FROM_NAME"]?.Trim() ?? "Детско здраве";

    public bool IsConfigured =>
        Uri.TryCreate(_scriptUrl, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps &&
        !string.IsNullOrWhiteSpace(_scriptSecret);

    public async Task SendAsync(string address, string subject, string htmlBody, string textBody)
    {
        if (!IsConfigured)
            throw new InvalidOperationException("Настройките за изпращане на имейли не са попълнени.");

        using var response = await httpClient.PostAsJsonAsync(_scriptUrl, new
        {
            secret = _scriptSecret,
            to = address,
            subject,
            textBody,
            htmlBody,
            senderName = _fromName
        });
        var responseBody = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            var safeBody = responseBody.Length > 300 ? responseBody[..300] : responseBody;
            throw new HttpRequestException(
                $"Google Apps Script returned HTTP {(int)response.StatusCode} ({response.StatusCode}): {WebUtility.HtmlDecode(safeBody)}");
        }

        AppsScriptEmailResult? result;
        try
        {
            result = System.Text.Json.JsonSerializer.Deserialize<AppsScriptEmailResult>(responseBody,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new InvalidOperationException("Google Apps Script response was not JSON. Confirm the deployed /exec URL and anonymous access setting.", ex);
        }
        if (result?.Ok != true)
            throw new InvalidOperationException("Google Apps Script не успя да изпрати имейла за потвърждение.");
    }

    private sealed record AppsScriptEmailResult(bool Ok);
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

    public async Task SendPasswordSetupAsync(IdentityUser user)
    {
        if (string.IsNullOrWhiteSpace(user.Email))
            throw new InvalidOperationException("Профилът няма имейл адрес.");

        var identityToken = await userManager.GeneratePasswordResetTokenAsync(user);
        var code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(identityToken));
        var link = QueryHelpers.AddQueryString(_publicAppUrl, new Dictionary<string, string?>
        {
            ["passwordSetup"] = "1",
            ["userId"] = user.Id,
            ["code"] = code
        });

        var safeEmail = HtmlEncoder.Default.Encode(user.Email);
        var safeLink = HtmlEncoder.Default.Encode(link);
        var subject = "Връзка за смяна на парола — Детско здраве";
        var html = $"<p>Получена е заявка за смяна на паролата за профила ви в „Детско здраве“.</p><p>Имейл за вход: <strong>{safeEmail}</strong></p><p>Изберете нова парола чрез защитената връзка. Никой от екипа няма достъп до текущата ви парола.</p><p><a href=\"{safeLink}\" style=\"display:inline-block;padding:12px 20px;background:#a2525f;color:#fff;text-decoration:none;border-radius:8px\">Задайте нова парола</a></p><p>Ако не сте очаквали това писмо, можете да го игнорирате.</p>";
        var text = $"Получена е заявка за смяна на паролата за профила ви в „Детско здраве“.\nИмейл за вход: {user.Email}\n\nЗадайте нова парола от тази защитена връзка:\n{link}\n\nАко не сте очаквали това писмо, можете да го игнорирате.";
        await emailSender.SendAsync(user.Email, subject, html, text);
    }
}
