namespace Ofertownia.Notifications.Templates;

public sealed record EmailTemplate
{
    public required string Name { get; init; }
    public required string Subject { get; init; }
    public required string Body { get; init; }
}
