using Ofertownia.Notifications.Api.Handlers;

namespace Ofertownia.Notifications.Api.Endpoints;

public static class HealthEndpoints
{
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/health", (HealthHandler handler, CancellationToken ct) => handler.CheckAsync(ct));
        return app;
    }
}
