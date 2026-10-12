namespace Ofertownia.Notifications.Contracts;

public sealed record SendTestNotificationResponse
{
    public required string Result { get; init; }
}
