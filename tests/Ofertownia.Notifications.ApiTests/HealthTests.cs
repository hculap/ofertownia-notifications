using System.Net;
using Ofertownia.Notifications.ApiTests.Clients;
using Ofertownia.Notifications.ApiTests.Infrastructure;
using Ofertownia.Notifications.Contracts;

namespace Ofertownia.Notifications.ApiTests;

public sealed class HealthTests : ApiTestBase
{
    [Test]
    [Category("Smoke")]
    public async Task Health_returns_ok_when_database_answers()
    {
        var response = await Api.GetHealthAsync();

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var body = await response.ReadJsonAsync<HealthResponse>();
        Assert.That(body.Status, Is.EqualTo("ok"));
    }
}
