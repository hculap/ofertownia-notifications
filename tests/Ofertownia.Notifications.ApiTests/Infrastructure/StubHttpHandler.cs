using System.Net;

namespace Ofertownia.Notifications.ApiTests.Infrastructure;

/// <summary>
/// Replaces another service over HTTP: answers configured <c>METHOD /path</c> routes and records
/// every request. Unknown routes return 404, like a missing resource on the real service.
/// </summary>
public sealed class StubHttpHandler : HttpMessageHandler
{
    private readonly Dictionary<string, Func<HttpRequestMessage, HttpResponseMessage>> _routes = new();

    public List<HttpRequestMessage> Requests { get; } = [];

    public void On(HttpMethod method, string path, Func<HttpRequestMessage, HttpResponseMessage> respond) =>
        _routes[$"{method} {path}"] = respond;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        lock (Requests)
        {
            Requests.Add(request);
        }

        return Task.FromResult(_routes.TryGetValue($"{request.Method} {request.RequestUri!.AbsolutePath}", out var respond)
            ? respond(request)
            : new HttpResponseMessage(HttpStatusCode.NotFound));
    }
}
