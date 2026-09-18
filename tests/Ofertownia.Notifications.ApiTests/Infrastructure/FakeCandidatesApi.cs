using System.Net;
using System.Net.Http.Json;

namespace Ofertownia.Notifications.ApiTests.Infrastructure;

/// <summary>The candidates service endpoints this service calls, answered by <see cref="StubHttpHandler"/>.</summary>
public sealed class FakeCandidatesApi(StubHttpHandler http)
{
    /// <summary>Candidate with active consent for the current recruitment: the contact contains the address.</summary>
    public void GivenContactWithConsent(int candidateId, string email) =>
        GivenContact(candidateId, email, consentActive: true);

    /// <summary>Candidate without active consent: the candidates service returns the contact without an address.</summary>
    public void GivenContactWithoutConsent(int candidateId) =>
        GivenContact(candidateId, email: null, consentActive: false);

    private void GivenContact(int candidateId, string? email, bool consentActive) =>
        http.On(HttpMethod.Get, $"/internal/candidates/{candidateId}/contact", _ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new { candidateId, email, consentActive }),
        });
}
