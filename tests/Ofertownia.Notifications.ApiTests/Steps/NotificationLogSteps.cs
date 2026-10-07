using Dapper;
using Npgsql;
using Ofertownia.Notifications.Log;

namespace Ofertownia.Notifications.ApiTests.Steps;

/// <summary>A <c>notification_log</c> row without its generated id.</summary>
public sealed record LoggedNotification(
    int? ApplicationId,
    int? OfferId,
    string Template,
    string Result,
    string? Reason,
    DateTimeOffset CreatedAt);

public sealed class NotificationLogSteps(NpgsqlDataSource database)
{
    public async Task GivenEntriesAsync(params LoggedNotification[] entries)
    {
        await using var connection = await database.OpenConnectionAsync();
        await connection.ExecuteAsync(
            """
            insert into notification_log (application_id, offer_id, template, result, reason, created_at)
            values (@ApplicationId, @OfferId, @Template, @Result, @Reason, @CreatedAt)
            """,
            entries);
    }

    /// <summary>All log rows in the order they were written.</summary>
    public async Task<IReadOnlyList<LoggedNotification>> EntriesAsync()
    {
        await using var connection = await database.OpenConnectionAsync();
        var rows = await connection.QueryAsync<NotificationLogEntry>(
            "select id, application_id, offer_id, template, result, reason, created_at from notification_log order by id");
        return rows
            .Select(row => new LoggedNotification(row.ApplicationId, row.OfferId, row.Template, row.Result, row.Reason, row.CreatedAt))
            .ToList();
    }
}
