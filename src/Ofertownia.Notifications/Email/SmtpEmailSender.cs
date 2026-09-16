using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;

namespace Ofertownia.Notifications.Email;

/// <summary>
/// Sends plain-text e-mails through the SMTP server from <c>Smtp:Host</c> and <c>Smtp:Port</c>
/// (no TLS, no authentication; locally and in compose this is Mailpit).
/// </summary>
public sealed class SmtpEmailSender(IOptions<SmtpOptions> options) : IEmailSender
{
    public const string FromAddress = "powiadomienia@ofertownia.example.test";
    public const string FromName = "Ofertownia";

    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        var settings = options.Value;
        using var client = new SmtpClient { Timeout = (int)Timeout.TotalMilliseconds };

        try
        {
            await client.ConnectAsync(settings.Host, settings.Port, SecureSocketOptions.None, cancellationToken);
            await client.SendAsync(CreateMimeMessage(message), cancellationToken);
            await client.DisconnectAsync(quit: true, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            throw new EmailDeliveryException($"Sending e-mail through {settings.Host}:{settings.Port} failed.", exception);
        }
    }

    public static MimeMessage CreateMimeMessage(EmailMessage message)
    {
        var mime = new MimeMessage();
        mime.From.Add(new MailboxAddress(FromName, FromAddress));
        mime.To.Add(MailboxAddress.Parse(message.To));
        mime.Subject = message.Subject;
        mime.Body = new TextPart(TextFormat.Plain) { Text = message.Body };
        return mime;
    }
}
