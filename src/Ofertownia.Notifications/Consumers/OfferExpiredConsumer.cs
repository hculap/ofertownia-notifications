using MassTransit;
using Ofertownia.Events;
using Ofertownia.Notifications.Clients;
using Ofertownia.Notifications.Templates;

namespace Ofertownia.Notifications.Consumers;

/// <summary>Tells the employer, at the employer's contact address, that an offer has expired.</summary>
public sealed class OfferExpiredConsumer(OffersClient offers, NotificationSender notifications) : IConsumer<OfferExpired>
{
    public async Task Consume(ConsumeContext<OfferExpired> context)
    {
        var expired = context.Message;
        var cancellationToken = context.CancellationToken;

        var offer = await offers.GetOfferAsync(expired.OfferId, cancellationToken);

        await notifications.SendAsync(new Notification
        {
            Template = TemplateNames.OfferExpired,
            Recipient = offer.EmployerContactEmail,
            OfferId = expired.OfferId,
            Values = new Dictionary<string, string>
            {
                ["offerTitle"] = offer.Title,
                ["expiredAt"] = TemplateRenderer.FormatDateTime(expired.ExpiredAt),
            },
        }, cancellationToken);
    }
}
