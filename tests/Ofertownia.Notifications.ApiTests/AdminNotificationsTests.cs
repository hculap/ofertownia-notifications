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

    [Test]
    public async Task List_is_empty_when_nothing_was_sent()
    {
        var log = await (await Api.ListNotificationsAsync()).ReadJsonAsync<NotificationLogResponse>();

        Assert.That(log.Items, Is.Empty);
    }
}
