using FluentMigrator;
using FluentMigrator.Postgres;

namespace Ofertownia.Notifications.Database.Migrations;

[Migration(2026090301)]
public sealed class CreateNotificationLogMigration : ForwardOnlyMigration
{
    public override void Up()
    {
        // The log stores identifiers and outcomes only, never recipients or message contents.
        Create.Table("notification_log")
            .WithColumn("id").AsInt64().NotNullable().PrimaryKey("pk_notification_log")
                .Identity(PostgresGenerationType.ByDefault)
            .WithColumn("application_id").AsInt32().Nullable()
            .WithColumn("offer_id").AsInt32().Nullable()
            .WithColumn("template").AsString(60).NotNullable()
            .WithColumn("result").AsString(10).NotNullable()
            .WithColumn("reason").AsString(40).Nullable()
            .WithColumn("created_at").AsDateTimeOffset().NotNullable();
    }
}
