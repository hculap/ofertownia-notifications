namespace Ofertownia.Notifications;

/// <summary>An e-mail built from a template for one recipient, with the identifiers it is logged under.</summary>
public sealed record Notification
{
    public required string Template { get; init; }
    public required string Recipient { get; init; }
    public required IReadOnlyDictionary<string, string> Values { get; init; }
    public int? ApplicationId { get; init; }
    public int? OfferId { get; init; }
}
