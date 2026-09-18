using System.Net.Http.Json;
using System.Text.Json;

namespace Ofertownia.Notifications.Clients;

/// <summary>Client of the candidates service (<c>Services:Candidates</c>).</summary>
public sealed class CandidatesClient(HttpClient http)
{
    /// <summary>
    /// Current contact of a candidate from <c>GET /internal/candidates/{id}/contact</c>.
    /// <see cref="CandidateContact.Email"/> is null when there is no active consent for the
    /// current recruitment or the profile is anonymized.
    /// </summary>
    public async Task<CandidateContact> GetContactAsync(int candidateId, CancellationToken cancellationToken) =>
        await http.GetFromJsonAsync<CandidateContact>(
            $"/internal/candidates/{candidateId}/contact", JsonSerializerOptions.Web, cancellationToken)
        ?? throw new InvalidOperationException($"Candidates service returned no contact for candidate {candidateId}.");
}

public sealed record CandidateContact
{
    public int CandidateId { get; init; }
    public string? Email { get; init; }
    public bool ConsentActive { get; init; }
}
