using System.Net;
using System.Net.Http.Json;

namespace Ofertownia.Notifications.ApiTests.Infrastructure;

/// <summary>The offers service endpoints this service calls, answered by <see cref="StubHttpHandler"/>.</summary>
public sealed class FakeOffersApi(StubHttpHandler http)
{
    public void GivenOffer(
        int id,
        string title = "Programista .NET",
        int employerId = 1,
        string employerName = "Kotwica Software",
        string employerContactEmail = "rekrutacja@kotwica-software.example.test",
        string status = "published") =>
        http.On(HttpMethod.Get, $"/internal/offers/{id}", _ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new
            {
                id,
                title,
                employerId,
                employerName,
                employerContactEmail,
                city = "Warszawa",
                category = "it",
                status,
                publishedAt = new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero),
                expiresAt = new DateTimeOffset(2026, 11, 19, 10, 0, 0, TimeSpan.Zero),
                acceptsApplications = status == "published",
            }),
        });
}
