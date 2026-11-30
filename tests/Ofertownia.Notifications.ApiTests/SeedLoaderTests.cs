using System.Globalization;
using Dapper;
using Microsoft.AspNetCore.Mvc.Testing;
using Ofertownia.Notifications.ApiTests.Clients;
using Ofertownia.Notifications.ApiTests.Infrastructure;
using Ofertownia.Notifications.ApiTests.Steps;
using Ofertownia.Notifications.Contracts;

namespace Ofertownia.Notifications.ApiTests;

public sealed class SeedLoaderTests : ApiTestBase
{
    private static readonly DateOnly DataDay = new(2026, 11, 20);

    private static string SeedDirectory => Path.Combine(TestContext.CurrentContext.TestDirectory, "seed");

    [Test]
    public async Task Seed_loads_notification_log_into_empty_database()
    {
        await using var seeded = WithSeed(DataDay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        seeded.CreateClient();

        Assert.That(await CountByResultAsync(), Is.EqualTo(new Dictionary<string, long>
        {
            ["sent"] = 700,
            ["skipped"] = 6,
            ["failed"] = 2,
        }));
    }

    [Test]
    public async Task Seed_resolves_timestamps_against_data_day()
    {
        await using var seeded = WithSeed(DataDay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        var api = new NotificationsApiClient(seeded.CreateClient());

        var log = await (await api.ListNotificationsAsync()).ReadJsonAsync<NotificationLogResponse>();

        var newest = log.Items[0];
        Assert.That((newest.ApplicationId, newest.OfferId, newest.Template, newest.Result),
            Is.EqualTo((30503, 107, "application-submitted", "sent")));
        Assert.That(newest.CreatedAt, Is.EqualTo(new DateTimeOffset(2026, 11, 19, 22, 40, 0, TimeSpan.Zero)));
    }

    [Test]
    public async Task Seed_does_not_change_templates_from_migration()
    {
        await using var seeded = WithSeed(DataDay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        seeded.CreateClient();

        await using var connection = await Database.OpenConnectionAsync();
        var names = await connection.QueryAsync<string>("select name from templates order by name");
        Assert.That(names, Is.EqualTo(new[] { "application-submitted", "offer-expired" }));
    }

    [Test]
    public async Task Seed_is_skipped_when_database_is_not_empty()
    {
        await NotificationLog.GivenEntriesAsync(
            new LoggedNotification(50001, 101, "application-submitted", "sent", null, Time.GetUtcNow()));

        await using var seeded = WithSeed(DataDay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        seeded.CreateClient();

        Assert.That(await NotificationLog.EntriesAsync(), Has.Count.EqualTo(1));
    }

    [Test]
    public async Task Start_fails_when_seed_is_enabled_without_data_day()
    {
        await using var seeded = WithSeed(dataDay: null);

        Assert.That(() => seeded.CreateClient(), Throws.Exception.With.Message.Contains("Seed:DataDay"));
    }

    private WebApplicationFactory<Program> WithSeed(string? dataDay) =>
        Factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("Seed:Enabled", "true");
            builder.UseSetting("Seed:Path", SeedDirectory);
            // Always set, so a Seed__DataDay variable from the shell cannot fill in a missing value.
            builder.UseSetting("Seed:DataDay", dataDay ?? "");
        });

    private async Task<Dictionary<string, long>> CountByResultAsync()
    {
        await using var connection = await Database.OpenConnectionAsync();
        var rows = await connection.QueryAsync<(string Result, long Count)>(
            "select result, count(*) from notification_log group by result");
        return rows.ToDictionary(row => row.Result, row => row.Count);
    }
}
