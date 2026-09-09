using System.Net;
using Ofertownia.Notifications.ApiTests.Clients;
using Ofertownia.Notifications.ApiTests.Infrastructure;

namespace Ofertownia.Notifications.ApiTests;

public sealed class ProblemDetailsTests : ApiTestBase
{
    [Test]
    public async Task Unknown_route_returns_problem_details_with_polish_title()
    {
        var response = await Api.GetAsync("/no-such-route");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
        var problem = await response.ReadProblemAsync();
        Assert.That(problem.Title, Is.EqualTo("Nie znaleziono"));
    }
}
