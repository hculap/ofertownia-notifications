namespace Ofertownia.Notifications.Contracts;

public sealed record HealthResponse
{
    public required string Status { get; init; }
}
