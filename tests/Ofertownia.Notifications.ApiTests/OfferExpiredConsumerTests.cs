using Ofertownia.Events;
using Ofertownia.Notifications.ApiTests.Infrastructure;
using Ofertownia.Notifications.ApiTests.Steps;

namespace Ofertownia.Notifications.ApiTests;

public sealed class OfferExpiredConsumerTests : ApiTestBase
{
    private static readonly DateTimeOffset ExpiredAt = new(2026, 11, 10, 11, 5, 0, TimeSpan.Zero);

    [Test]
    public async Task Sends_expiry_notice_to_employer_contact_address_and_logs_it_as_sent()
    {
        OffersApi.GivenOffer(103, title: "Tester oprogramowania", status: "expired",
            employerContactEmail: "rekrutacja@kotwica-software.example.test");

        await Harness.Bus.Publish(new OfferExpired { OfferId = 103, EmployerId = 1, ExpiredAt = ExpiredAt });

        Assert.That(await Harness.Consumed.Any<OfferExpired>(), Is.True);
        var mail = Inbox.Messages.Single();
        Assert.That(mail.To, Is.EqualTo("rekrutacja@kotwica-software.example.test"));
        Assert.That(mail.Subject, Is.EqualTo("Ogłoszenie wygasło: Tester oprogramowania"));
        Assert.That(mail.Body, Does.Contain("„Tester oprogramowania” wygasło 10.11.2026 11:05 UTC"));
        Assert.That(await NotificationLog.EntriesAsync(), Is.EqualTo(new[]
        {
            new LoggedNotification(null, 103, "offer-expired", "sent", null, Time.GetUtcNow()),
        }));
    }

    [Test]
    public async Task Logs_failed_delivery_when_mail_server_is_unavailable()
    {
        OffersApi.GivenOffer(103, status: "expired");
        Inbox.ServerUnavailable = true;

        await Harness.Bus.Publish(new OfferExpired { OfferId = 103, EmployerId = 1, ExpiredAt = ExpiredAt });

        Assert.That(await Harness.Consumed.Any<OfferExpired>(), Is.True);
        Assert.That(await NotificationLog.EntriesAsync(), Is.EqualTo(new[]
        {
            new LoggedNotification(null, 103, "offer-expired", "failed", "smtp_error", Time.GetUtcNow()),
        }));
    }
}
