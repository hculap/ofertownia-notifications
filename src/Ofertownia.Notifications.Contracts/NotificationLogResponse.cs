namespace Ofertownia.Notifications.Contracts;

public sealed record NotificationLogResponse
{
    public required IReadOnlyList<NotificationLogItem> Items { get; init; }
}

public sealed record NotificationLogItem
{
    public long Id { get; init; }
    public int? ApplicationId { get; init; }
    public int? OfferId { get; init; }
    public required string Template { get; init; }
    public required string Result { get; init; }
    public string? Reason { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
