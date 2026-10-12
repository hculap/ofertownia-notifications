using Ofertownia.Notifications.Api.Http;
using Ofertownia.Notifications.Contracts;
using Ofertownia.Notifications.Email;
using Ofertownia.Notifications.Log;
using Ofertownia.Notifications.Templates;

namespace Ofertownia.Notifications.Api.Handlers;

public sealed class AdminNotificationsHandler(
    NotificationLogRepository notificationLog,
    TemplatesRepository templates,
    TemplateRenderer renderer,
    IEmailSender emailSender,
    TimeProvider time,
    ILogger<AdminNotificationsHandler> logger)
{
    public const int LatestEntriesCount = 50;

    public async Task<IResult> ListLatestAsync(CancellationToken cancellationToken)
    {
        var entries = await notificationLog.ListLatestAsync(LatestEntriesCount, cancellationToken);
        return TypedResults.Ok(new NotificationLogResponse
        {
            Items = entries.Select(entry => new NotificationLogItem
            {
                Id = entry.Id,
                ApplicationId = entry.ApplicationId,
                OfferId = entry.OfferId,
                Template = entry.Template,
                Result = entry.Result,
                Reason = entry.Reason,
                CreatedAt = entry.CreatedAt,
            }).ToList(),
        });
    }

    /// <summary>
    /// Renders a template with sample values and sends it to <see cref="TemplateSamples.Recipient"/>.
    /// The test message is not written to the notification log.
    /// </summary>
    public async Task<IResult> SendTestAsync(SendTestNotificationRequest request, CancellationToken cancellationToken)
    {
        if (request.Template is not { } templateName || !TemplateNames.All.Contains(templateName))
        {
            return ApiProblems.Validation(ValidationErrors.For("template",
                $"Nieznany szablon. Dozwolone wartości: {string.Join(", ", TemplateNames.All)}."));
        }

        var template = await templates.FindAsync(templateName, cancellationToken)
            ?? throw new InvalidOperationException($"E-mail template '{templateName}' does not exist.");
        var rendered = renderer.Render(template, TemplateSamples.ValuesFor(templateName, time.GetUtcNow()));

        var result = NotificationResults.Sent;
        try
        {
            await emailSender.SendAsync(new EmailMessage(TemplateSamples.Recipient, rendered.Subject, rendered.Body), cancellationToken);
        }
        catch (EmailDeliveryException exception)
        {
            logger.LogWarning("Sending test e-mail {Template} failed: {Error}",
                templateName, exception.InnerException?.GetType().Name ?? nameof(EmailDeliveryException));
            result = NotificationResults.Failed;
        }

        logger.LogInformation("Test e-mail {Template}: {Result}", templateName, result);
        return TypedResults.Accepted((string?)null, new SendTestNotificationResponse { Result = result });
    }
}
