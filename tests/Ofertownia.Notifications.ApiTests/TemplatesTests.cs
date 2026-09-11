using Microsoft.Extensions.DependencyInjection;
using Ofertownia.Notifications.ApiTests.Infrastructure;
using Ofertownia.Notifications.Templates;

namespace Ofertownia.Notifications.ApiTests;

public sealed class TemplatesTests : ApiTestBase
{
    [TestCase(TemplateNames.ApplicationSubmitted, "Potwierdzenie aplikacji: {{offerTitle}}")]
    [TestCase(TemplateNames.OfferExpired, "Ogłoszenie wygasło: {{offerTitle}}")]
    public async Task Migrations_add_polish_email_templates(string name, string subject)
    {
        var templates = Factory.Services.GetRequiredService<TemplatesRepository>();

        var template = await templates.FindAsync(name, CancellationToken.None);

        Assert.That(template, Is.Not.Null);
        Assert.That(template!.Subject, Is.EqualTo(subject));
        Assert.That(template.Body, Does.StartWith("Dzień dobry,"));
    }
}
