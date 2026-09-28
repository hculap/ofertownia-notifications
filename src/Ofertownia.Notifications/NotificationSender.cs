using Microsoft.Extensions.Logging;
using Ofertownia.Notifications.Email;
using Ofertownia.Notifications.Log;
using Ofertownia.Notifications.Templates;

namespace Ofertownia.Notifications;

/// <summary>
/// Renders a template, sends the e-mail and records the outcome in the notification log.
/// A delivery failure is recorded as <c>failed</c> with reason <c>smtp_error</c> and the event counts as handled.
/// </summary>
public sealed class NotificationSender(
    TemplatesRepository templates,
    TemplateRenderer renderer,
    IEmailSender emailSender,
    NotificationLogRepository notificationLog,
    TimeProvider time,
    ILogger<NotificationSender> logger)
{
    public async Task SendAsync(Notification notification, CancellationToken cancellationToken)
    {
        var template = await templates.FindAsync(notification.Template, cancellationToken)
            ?? throw new InvalidOperationException($"E-mail template '{notification.Template}' does not exist.");
        var rendered = renderer.Render(template, notification.Values);

        try
        {
            await emailSender.SendAsync(new EmailMessage(notification.Recipient, rendered.Subject, rendered.Body), cancellationToken);
        }
        catch (EmailDeliveryException exception)
        {
            // The mail server's reply may quote the recipient address, so only the exception type is logged.
            logger.LogWarning("Sending {Template} for application {ApplicationId}, offer {OfferId} failed: {Error}",
                notification.Template, notification.ApplicationId, notification.OfferId,
                exception.InnerException?.GetType().Name ?? nameof(EmailDeliveryException));

            await LogAsync(notification.Template, notification.ApplicationId, notification.OfferId,
                NotificationResults.Failed, NotificationReasons.SmtpError, cancellationToken);
            return;
        }

        await LogAsync(notification.Template, notification.ApplicationId, notification.OfferId,
            NotificationResults.Sent, reason: null, cancellationToken);
    }

    /// <summary>Records that a notification was not sent, with the reason.</summary>
    public Task SkipAsync(string template, int? applicationId, int? offerId, string reason, CancellationToken cancellationToken) =>
        LogAsync(template, applicationId, offerId, NotificationResults.Skipped, reason, cancellationToken);

    private async Task LogAsync(
        string template, int? applicationId, int? offerId, string result, string? reason, CancellationToken cancellationToken)
    {
        await notificationLog.AddAsync(new NotificationLogEntry
        {
            ApplicationId = applicationId,
            OfferId = offerId,
            Template = template,
            Result = result,
            Reason = reason,
            CreatedAt = time.GetUtcNow(),
        }, cancellationToken);

        logger.LogInformation(
            "Notification {Template} for application {ApplicationId}, offer {OfferId}: {Result}, reason {Reason}",
            template, applicationId, offerId, result, reason ?? "none");
    }
}
