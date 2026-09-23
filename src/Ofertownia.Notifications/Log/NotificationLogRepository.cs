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
}
