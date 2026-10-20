namespace Ofertownia.Notifications.Seeding;

/// <summary>Shape of <c>notifications-seed.json</c>. Timestamps are relative, see <see cref="SeedTime"/>.</summary>
public sealed record NotificationsSeedFile
{
    public int Format { get; init; }
    public required IReadOnlyList<NotificationLogSeed> NotificationLog { get; init; }
}

public sealed record NotificationLogSeed(
    int? ApplicationId,
    int? OfferId,
    string Template,
    string Result,
    string? Reason,
    string CreatedAt);
