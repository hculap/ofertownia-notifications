namespace Ofertownia.Notifications.Contracts;

public sealed record SendTestNotificationRequest
{
    public string? Template { get; init; }
}
