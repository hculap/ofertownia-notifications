using Dapper;
using Npgsql;

namespace Ofertownia.Notifications.Log;

public sealed class NotificationLogRepository(NpgsqlDataSource dataSource)
{
    public async Task AddAsync(NotificationLogEntry entry, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await connection.ExecuteAsync(new CommandDefinition(
            """
            insert into notification_log (application_id, offer_id, template, result, reason, created_at)
            values (@ApplicationId, @OfferId, @Template, @Result, @Reason, @CreatedAt)
            """,
            entry,
            cancellationToken: cancellationToken));
    }

    /// <summary>The most recent entries, newest first.</summary>
    public async Task<IReadOnlyList<NotificationLogEntry>> ListLatestAsync(int count, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        var rows = await connection.QueryAsync<NotificationLogEntry>(new CommandDefinition(
            """
            select id, application_id, offer_id, template, result, reason, created_at
            from notification_log
            order by created_at desc, id desc
            limit @count
            """,
            new { count },
            cancellationToken: cancellationToken));
        return rows.AsList();
    }
}
