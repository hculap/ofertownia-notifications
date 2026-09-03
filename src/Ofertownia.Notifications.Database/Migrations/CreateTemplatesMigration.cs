using FluentMigrator;

namespace Ofertownia.Notifications.Database.Migrations;

[Migration(2026090302)]
public sealed class CreateTemplatesMigration : ForwardOnlyMigration
{
    public override void Up()
    {
        Create.Table("templates")
            .WithColumn("name").AsString(60).NotNullable().PrimaryKey("pk_templates")
            .WithColumn("subject").AsString(200).NotNullable()
            .WithColumn("body").AsString().NotNullable()
            .WithColumn("updated_at").AsDateTimeOffset().NotNullable();
    }
}
