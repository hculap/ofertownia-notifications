using System.Globalization;
using MassTransit;
using Ofertownia.Events;
using Ofertownia.Notifications.Clients;
using Ofertownia.Notifications.Log;
using Ofertownia.Notifications.Templates;

namespace Ofertownia.Notifications.Consumers;

/// <summary>Sends the candidate a confirmation that the application was submitted.</summary>
public sealed class ApplicationSubmittedConsumer(
    CandidatesClient candidates,
    OffersClient offers,
    NotificationSender notifications) : IConsumer<ApplicationSubmitted>
{
    public async Task Consume(ConsumeContext<ApplicationSubmitted> context)
    {
        var submitted = context.Message;
        var cancellationToken = context.CancellationToken;

        // The address is read when sending, not taken from the application: the candidates service
        // returns it only while the candidate's consent for the current recruitment is active.
        var contact = await candidates.GetContactAsync(submitted.CandidateId, cancellationToken);
        if (contact.Email is null)
        {
            await notifications.SkipAsync(TemplateNames.ApplicationSubmitted, submitted.ApplicationId, submitted.OfferId,
                NotificationReasons.NoConsent, cancellationToken);
            return;
        }

        var offer = await offers.GetOfferAsync(submitted.OfferId, cancellationToken);

        await notifications.SendAsync(new Notification
        {
            Template = TemplateNames.ApplicationSubmitted,
            Recipient = contact.Email,
            ApplicationId = submitted.ApplicationId,
            OfferId = submitted.OfferId,
            Values = new Dictionary<string, string>
            {
                ["offerTitle"] = offer.Title,
                ["employerName"] = offer.EmployerName,
                ["applicationId"] = submitted.ApplicationId.ToString(CultureInfo.InvariantCulture),
            },
        }, cancellationToken);
    }
}
