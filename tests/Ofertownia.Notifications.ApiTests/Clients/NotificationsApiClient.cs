using System.Net.Http.Json;
using Ofertownia.Notifications.Contracts;

namespace Ofertownia.Notifications.ApiTests.Clients;

/// <summary>Typed wrapper over the service HTTP API. The admin endpoints need no demo headers.</summary>
public sealed class NotificationsApiClient(HttpClient http)
{
    public Task<HttpResponseMessage> GetAsync(string uri) => http.GetAsync(uri);

    public Task<HttpResponseMessage> GetHealthAsync() => http.GetAsync("/health");

    public Task<HttpResponseMessage> ListNotificationsAsync() => http.GetAsync("/admin/notifications");

    public Task<HttpResponseMessage> SendTestNotificationAsync(string? template) =>
        http.PostAsJsonAsync("/admin/notifications/test", new SendTestNotificationRequest { Template = template });
}
