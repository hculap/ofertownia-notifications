using Dapper;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Npgsql;
using Ofertownia.Notifications.ApiTests.Clients;
using Ofertownia.Notifications.ApiTests.Steps;

namespace Ofertownia.Notifications.ApiTests.Infrastructure;

/// <summary>
/// Starts a fresh API host for every test against the shared Postgres container
/// and empties all data tables before the test runs.
/// </summary>
public abstract class ApiTestBase
{
    protected ApiFactory Factory { get; private set; } = null!;
    protected NotificationsApiClient Api { get; private set; } = null!;
    protected NotificationLogSteps NotificationLog { get; private set; } = null!;
    protected FakeTimeProvider Time => Factory.Time;
    protected ITestHarness Harness => Factory.Services.GetTestHarness();
    protected InMemoryEmailSender Inbox => Factory.Inbox;
    protected FakeOffersApi OffersApi => new(Factory.OffersHttp);
    protected FakeCandidatesApi CandidatesApi => new(Factory.CandidatesHttp);
    protected NpgsqlDataSource Database => Factory.Services.GetRequiredService<NpgsqlDataSource>();

    [SetUp]
    public async Task StartApiAsync()
    {
        Factory = new ApiFactory();
        Api = new NotificationsApiClient(Factory.CreateClient());
        NotificationLog = new NotificationLogSteps(Database);
        await TruncateAllTablesAsync();
    }

    [TearDown]
    public async Task StopApiAsync()
    {
        await Factory.DisposeAsync();
    }

    /// <summary>Template rows come from a migration, so the <c>templates</c> table is kept.</summary>
    private async Task TruncateAllTablesAsync()
    {
        await using var connection = await Database.OpenConnectionAsync();
        var tables = (await connection.QueryAsync<string>(
            """
            select quote_ident(tablename)
            from pg_tables
            where schemaname = 'public' and tablename not in ('schema_versions', 'templates')
            """)).ToList();

        if (tables.Count > 0)
        {
            await connection.ExecuteAsync($"truncate {string.Join(", ", tables)} restart identity cascade");
        }
    }
}
