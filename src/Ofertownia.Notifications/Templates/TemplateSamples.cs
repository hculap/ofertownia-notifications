namespace Ofertownia.Notifications.Templates;

/// <summary>Sample values for checking how a template looks without real applications or offers.</summary>
public static class TemplateSamples
{
    public const string Recipient = "test@example.test";

    public static IReadOnlyDictionary<string, string> ValuesFor(string templateName, DateTimeOffset now) => templateName switch
    {
        TemplateNames.ApplicationSubmitted => new Dictionary<string, string>
        {
            ["offerTitle"] = "Programista .NET",
            ["employerName"] = "Kotwica Software",
            ["applicationId"] = "50001",
        },
        TemplateNames.OfferExpired => new Dictionary<string, string>
        {
            ["offerTitle"] = "Programista .NET",
            ["expiredAt"] = TemplateRenderer.FormatDateTime(now),
        },
        _ => throw new ArgumentOutOfRangeException(nameof(templateName), templateName, "Unknown template."),
    };
}
