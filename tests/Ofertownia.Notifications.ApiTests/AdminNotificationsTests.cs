using System.Net;
using Ofertownia.Notifications.ApiTests.Clients;
using Ofertownia.Notifications.ApiTests.Infrastructure;
using Ofertownia.Notifications.ApiTests.Steps;
using Ofertownia.Notifications.Contracts;

namespace Ofertownia.Notifications.ApiTests;

public sealed class AdminNotificationsTests : ApiTestBase
{
    [Test]
    public async Task List_returns_the_50_latest_entries_newest_first()
    {
        var now = Time.GetUtcNow();
        await NotificationLog.GivenEntriesAsync(Enumerable.Range(1, 55)
            .Select(i => new LoggedNotification(30000 + i, 101, "application-submitted", "sent", null, now.AddMinutes(-i)))
            .ToArray());

        var response = await Api.ListNotificationsAsync();

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var log = await response.ReadJsonAsync<NotificationLogResponse>();
        Assert.That(log.Items, Has.Count.EqualTo(50));
        Assert.That(log.Items.Select(item => item.ApplicationId),
            Is.EqualTo(Enumerable.Range(1, 50).Select(i => (int?)(30000 + i))));
    }

    [Test]
    public async Task Entries_written_at_the_same_time_are_listed_by_id_descending()
    {
        var now = Time.GetUtcNow();
        await NotificationLog.GivenEntriesAsync(
            new LoggedNotification(30001, 101, "application-submitted", "sent", null, now),
            new LoggedNotification(30002, 101, "application-submitted", "sent", null, now));

        var log = await (await Api.ListNotificationsAsync()).ReadJsonAsync<NotificationLogResponse>();

        Assert.That(log.Items.Select(item => item.ApplicationId), Is.EqualTo(new int?[] { 30002, 30001 }));
    }

    [Test]
    public async Task Entry_contains_identifiers_and_outcome_with_nulls_written_out()
    {
        await NotificationLog.GivenEntriesAsync(
            new LoggedNotification(null, 103, "offer-expired", "sent", null, Time.GetUtcNow().AddHours(-1)));

        var json = await (await Api.ListNotificationsAsync()).Content.ReadAsStringAsync();

        Assert.That(json, Is.EqualTo(
            """{"items":[{"id":1,"applicationId":null,"offerId":103,"template":"offer-expired","result":"sent","reason":null,"createdAt":"2026-11-20T09:00:00+00:00"}]}"""));
    }

    [TestCase("application-submitted", "Potwierdzenie aplikacji: Programista .NET")]
    [TestCase("offer-expired", "Ogłoszenie wygasło: Programista .NET")]
    public async Task Test_email_renders_template_with_sample_values_and_sends_it_to_test_address(
        string template, string subject)
    {
        var response = await Api.SendTestNotificationAsync(template);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Accepted));
        var body = await response.ReadJsonAsync<SendTestNotificationResponse>();
        Assert.That(body.Result, Is.EqualTo("sent"));
        var mail = Inbox.Messages.Single();
        Assert.That(mail.To, Is.EqualTo("test@example.test"));
        Assert.That(mail.Subject, Is.EqualTo(subject));
        Assert.That(mail.Body, Does.Not.Contain("{{"));
        Assert.That(await NotificationLog.EntriesAsync(), Is.Empty);
    }

    [Test]
    public async Task Test_email_reports_failure_when_mail_server_is_unavailable()
    {
        Inbox.ServerUnavailable = true;

        var response = await Api.SendTestNotificationAsync("offer-expired");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Accepted));
        var body = await response.ReadJsonAsync<SendTestNotificationResponse>();
        Assert.That(body.Result, Is.EqualTo("failed"));
        Assert.That(await NotificationLog.EntriesAsync(), Is.Empty);
    }

    [TestCase("newsletter")]
    [TestCase(null)]
    public async Task Test_email_returns_400_for_unknown_template(string? template)
    {
        var response = await Api.SendTestNotificationAsync(template);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        var problem = await response.ReadProblemAsync();
        Assert.That(problem.Title, Is.EqualTo("Nieprawidłowe dane"));
        Assert.That(problem.Errors, Does.ContainKey("template"));
        Assert.That(Inbox.Messages, Is.Empty);
    }

    [Test]
    public async Task List_is_empty_when_nothing_was_sent()
    {
        var log = await (await Api.ListNotificationsAsync()).ReadJsonAsync<NotificationLogResponse>();

        Assert.That(log.Items, Is.Empty);
    }
}
