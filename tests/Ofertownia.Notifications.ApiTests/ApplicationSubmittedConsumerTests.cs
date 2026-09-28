using Ofertownia.Events;
using Ofertownia.Notifications.ApiTests.Infrastructure;
using Ofertownia.Notifications.ApiTests.Steps;

namespace Ofertownia.Notifications.ApiTests;

public sealed class ApplicationSubmittedConsumerTests : ApiTestBase
{
    [Test]
    public async Task Sends_confirmation_to_candidate_and_logs_it_as_sent()
    {
        CandidatesApi.GivenContactWithConsent(2001, "karolina.wieczorek.2001@example.test");
        OffersApi.GivenOffer(101, title: "Programista .NET", employerName: "Kotwica Software");

        await Harness.Bus.Publish(Submitted(applicationId: 50001, candidateId: 2001, offerId: 101));

        Assert.That(await Harness.Consumed.Any<ApplicationSubmitted>(), Is.True);
        var mail = Inbox.Messages.Single();
        Assert.That(mail.To, Is.EqualTo("karolina.wieczorek.2001@example.test"));
        Assert.That(mail.Subject, Is.EqualTo("Potwierdzenie aplikacji: Programista .NET"));
        Assert.That(mail.Body, Does.Contain("w firmie Kotwica Software").And.Contain("numer 50001"));
        Assert.That(await NotificationLog.EntriesAsync(), Is.EqualTo(new[]
        {
            new LoggedNotification(50001, 101, "application-submitted", "sent", null, Time.GetUtcNow()),
        }));
    }

    [Test]
    public async Task Skips_confirmation_when_candidate_has_no_active_consent()
    {
        CandidatesApi.GivenContactWithoutConsent(2003);
        OffersApi.GivenOffer(101);

        await Harness.Bus.Publish(Submitted(applicationId: 50002, candidateId: 2003, offerId: 101));

        Assert.That(await Harness.Consumed.Any<ApplicationSubmitted>(), Is.True);
        Assert.That(Inbox.Messages, Is.Empty);
        Assert.That(await NotificationLog.EntriesAsync(), Is.EqualTo(new[]
        {
            new LoggedNotification(50002, 101, "application-submitted", "skipped", "no_consent", Time.GetUtcNow()),
        }));
    }

    [Test]
    public async Task Logs_failed_delivery_without_failing_the_message_when_mail_server_is_unavailable()
    {
        CandidatesApi.GivenContactWithConsent(2001, "karolina.wieczorek.2001@example.test");
        OffersApi.GivenOffer(101);
        Inbox.ServerUnavailable = true;

        await Harness.Bus.Publish(Submitted(applicationId: 50003, candidateId: 2001, offerId: 101));

        Assert.That(await Harness.Consumed.Any<ApplicationSubmitted>(), Is.True);
        Assert.That(Harness.Consumed.Select<ApplicationSubmitted>().Single().Exception, Is.Null);
        Assert.That(await NotificationLog.EntriesAsync(), Is.EqualTo(new[]
        {
            new LoggedNotification(50003, 101, "application-submitted", "failed", "smtp_error", Time.GetUtcNow()),
        }));
    }

    private ApplicationSubmitted Submitted(int applicationId, int candidateId, int offerId) => new()
    {
        ApplicationId = applicationId,
        CandidateId = candidateId,
        OfferId = offerId,
        EmployerId = 1,
        Source = "list",
        SubmittedAt = Time.GetUtcNow(),
    };
}
