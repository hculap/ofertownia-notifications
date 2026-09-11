using Dapper;
using Npgsql;

namespace Ofertownia.Notifications.Templates;

public sealed class TemplatesRepository(NpgsqlDataSource dataSource)
{
    public async Task<EmailTemplate?> FindAsync(string name, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<EmailTemplate>(new CommandDefinition(
            "select name, subject, body from templates where name = @name",
            new { name },
            cancellationToken: cancellationToken));
    }
}
