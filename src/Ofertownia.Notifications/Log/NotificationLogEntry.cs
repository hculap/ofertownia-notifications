namespace Ofertownia.Notifications.Log;

/// <summary>One row of <c>notification_log</c>: identifiers and outcome only, no recipient or contents.</summary>
public sealed record NotificationLogEntry
{
    public long Id { get; init; }
    public int? ApplicationId { get; init; }
    public int? OfferId { get; init; }
    public required string Template { get; init; }
    public required string Result { get; init; }
    public string? Reason { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
