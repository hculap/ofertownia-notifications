namespace Ofertownia.Notifications.ApiTests.Clients;

/// <summary>Typed wrapper over the service HTTP API.</summary>
public sealed class NotificationsApiClient(HttpClient http)
{
    public Task<HttpResponseMessage> GetAsync(string uri) => http.GetAsync(uri);

    public Task<HttpResponseMessage> GetHealthAsync() => http.GetAsync("/health");
}
