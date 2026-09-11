using System.Globalization;
using Ofertownia.Notifications.Templates;

namespace Ofertownia.Notifications.UnitTests;

public sealed class TemplateRendererTests
{
    private readonly TemplateRenderer _renderer = new();

    [Test]
    public void Fills_placeholders_in_subject_and_body()
    {
        var template = Template(subject: "Potwierdzenie aplikacji: {{offerTitle}}",
            body: "Aplikacja {{applicationId}} na stanowisko „{{offerTitle}}” w firmie {{employerName}}.");

        var rendered = _renderer.Render(template, new Dictionary<string, string>
        {
            ["offerTitle"] = "Programista .NET",
            ["employerName"] = "Kotwica Software",
            ["applicationId"] = "50001",
        });

        Assert.That(rendered.Subject, Is.EqualTo("Potwierdzenie aplikacji: Programista .NET"));
        Assert.That(rendered.Body, Is.EqualTo("Aplikacja 50001 na stanowisko „Programista .NET” w firmie Kotwica Software."));
    }

    [Test]
    public void Placeholder_without_value_stays_unchanged()
    {
        var rendered = _renderer.Render(Template(body: "Wygasło {{expiredAt}}."), new Dictionary<string, string>());

        Assert.That(rendered.Body, Is.EqualTo("Wygasło {{expiredAt}}."));
    }

    [Test]
    public void Values_are_not_scanned_for_placeholders_again()
    {
        var rendered = _renderer.Render(Template(body: "{{offerTitle}}"), new Dictionary<string, string>
        {
            ["offerTitle"] = "Kierowca {{employerName}}",
            ["employerName"] = "Szybki Kurier Północ",
        });

        Assert.That(rendered.Body, Is.EqualTo("Kierowca {{employerName}}"));
    }

    [Test]
    public void Placeholder_names_are_case_sensitive()
    {
        var rendered = _renderer.Render(Template(body: "{{OfferTitle}}"), new Dictionary<string, string>
        {
            ["offerTitle"] = "Programista .NET",
        });

        Assert.That(rendered.Body, Is.EqualTo("{{OfferTitle}}"));
    }

    [TestCase("2026-11-10T11:05:00+00:00", "10.11.2026 11:05 UTC")]
    [TestCase("2026-11-10T00:30:00+01:00", "09.11.2026 23:30 UTC")]
    public void Formats_date_and_time_in_utc(string value, string expected)
    {
        Assert.That(TemplateRenderer.FormatDateTime(DateTimeOffset.Parse(value, CultureInfo.InvariantCulture)),
            Is.EqualTo(expected));
    }

    private static EmailTemplate Template(string subject = "Temat", string body = "Treść") =>
        new() { Name = "application-submitted", Subject = subject, Body = body };
}
