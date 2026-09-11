namespace Ofertownia.Notifications.Templates;

/// <summary>Names of the e-mail templates stored in the <c>templates</c> table.</summary>
public static class TemplateNames
{
    public const string ApplicationSubmitted = "application-submitted";
    public const string OfferExpired = "offer-expired";

    public static readonly IReadOnlyList<string> All = [ApplicationSubmitted, OfferExpired];
}
