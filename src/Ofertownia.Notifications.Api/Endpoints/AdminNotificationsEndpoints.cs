using Ofertownia.Notifications.Api.Handlers;
using Ofertownia.Notifications.Contracts;

namespace Ofertownia.Notifications.Api.Endpoints;

/// <summary>Endpoints for the team running the service, in the internal network. No demo headers.</summary>
public static class AdminNotificationsEndpoints
{
    public static IEndpointRouteBuilder MapAdminNotificationsEndpoints(this IEndpointRouteBuilder app)
    {
        var admin = app.MapGroup("/admin/notifications");

        admin.MapGet("/", (AdminNotificationsHandler handler, CancellationToken ct) => handler.ListLatestAsync(ct));

        admin.MapPost("/test",
            (SendTestNotificationRequest request, AdminNotificationsHandler handler, CancellationToken ct) =>
                handler.SendTestAsync(request, ct));

        return app;
    }
}
