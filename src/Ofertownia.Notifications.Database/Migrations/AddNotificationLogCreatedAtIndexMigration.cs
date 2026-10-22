using FluentMigrator;

namespace Ofertownia.Notifications.Database.Migrations;

[Migration(2026102201)]
public sealed class AddNotificationLogCreatedAtIndexMigration : ForwardOnlyMigration
{
    public override void Up()
    {
        Create.Index("ix_notification_log_created_at_id")
            .OnTable("notification_log")
            .OnColumn("created_at").Descending()
            .OnColumn("id").Descending();
    }
}
