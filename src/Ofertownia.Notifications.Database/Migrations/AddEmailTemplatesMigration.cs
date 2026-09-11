using FluentMigrator;

namespace Ofertownia.Notifications.Database.Migrations;

[Migration(2026091101)]
public sealed class AddEmailTemplatesMigration : ForwardOnlyMigration
{
    public override void Up()
    {
        Insert.IntoTable("templates")
            .Row(new
            {
                name = "application-submitted",
                subject = "Potwierdzenie aplikacji: {{offerTitle}}",
                body = """
                    Dzień dobry,

                    dziękujemy za aplikację na stanowisko „{{offerTitle}}” w firmie {{employerName}}.
                    Aplikacja ma numer {{applicationId}} i trafiła do pracodawcy.

                    Pozdrawiamy
                    Zespół Ofertowni
                    """,
                updated_at = RawSql.Insert("now()"),
            })
            .Row(new
            {
                name = "offer-expired",
                subject = "Ogłoszenie wygasło: {{offerTitle}}",
                body = """
                    Dzień dobry,

                    ogłoszenie „{{offerTitle}}” wygasło {{expiredAt}} i nie przyjmuje już aplikacji.
                    Aplikacje, które wpłynęły wcześniej, są nadal dostępne w panelu pracodawcy.

                    Pozdrawiamy
                    Zespół Ofertowni
                    """,
                updated_at = RawSql.Insert("now()"),
            });
    }
}
