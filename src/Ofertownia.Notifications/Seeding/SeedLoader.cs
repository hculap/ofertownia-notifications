using System.Globalization;
using System.Text.Json;
using Dapper;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Ofertownia.Notifications.Seeding;

/// <summary>
/// Loads demo data from <c>notifications-seed.json</c> on start, but only into an empty database
/// and only when <c>Seed:Enabled</c> is true. Everything is inserted in one transaction.
/// E-mail templates are not part of the seed: they come from a migration.
/// </summary>
public sealed class SeedLoader(
    NpgsqlDataSource dataSource,
    IOptions<SeedOptions> options,
    IHostEnvironment environment,
    ILogger<SeedLoader> logger)
{
    public const string FileName = "notifications-seed.json";
    private const int SupportedFormat = 1;

    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        var settings = options.Value;
        if (!settings.Enabled)
        {
            return;
        }

        var time = new SeedTime(SeedTime.ParseDataDay(settings.DataDay));

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        var hasEntries = await connection.ExecuteScalarAsync<bool>(new CommandDefinition(
            "select exists (select 1 from notification_log)", cancellationToken: cancellationToken));
        if (hasEntries)
        {
            logger.LogInformation("Seed skipped: database not empty");
            return;
        }

        var seed = await ReadAsync(Path.Combine(environment.ContentRootPath, settings.Path, FileName), cancellationToken);

        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await InsertNotificationLogAsync(connection, transaction, seed, time, cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        logger.LogInformation(
            "Seed loaded for data day {DataDay}: {NotificationLogEntries} notification log entries",
            time.DataDay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            seed.NotificationLog.Count);
    }

    private static async Task<NotificationsSeedFile> ReadAsync(string path, CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(path);
        var seed = await JsonSerializer.DeserializeAsync<NotificationsSeedFile>(stream, JsonSerializerOptions.Web, cancellationToken)
            ?? throw new InvalidOperationException($"Seed file '{path}' is empty.");

        return seed.Format == SupportedFormat
            ? seed
            : throw new InvalidOperationException($"Seed file '{path}' has unsupported format {seed.Format}.");
    }

    private static async Task InsertNotificationLogAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        NotificationsSeedFile seed,
        SeedTime time,
        CancellationToken cancellationToken)
    {
        var rows = seed.NotificationLog.Select(entry => new
        {
            entry.ApplicationId,
            entry.OfferId,
            entry.Template,
            entry.Result,
            entry.Reason,
            CreatedAt = time.Resolve(entry.CreatedAt),
        });

        await connection.ExecuteAsync(new CommandDefinition(
            """
            insert into notification_log (application_id, offer_id, template, result, reason, created_at)
            values (@ApplicationId, @OfferId, @Template, @Result, @Reason, @CreatedAt)
            """,
            rows, transaction, cancellationToken: cancellationToken));
    }
}
