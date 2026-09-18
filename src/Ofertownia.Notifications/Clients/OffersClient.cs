using System.Net.Http.Json;
using System.Text.Json;

namespace Ofertownia.Notifications.Clients;

/// <summary>Client of the offers service (<c>Services:Offers</c>).</summary>
public sealed class OffersClient(HttpClient http)
{
    /// <summary>Offer in any status with employer name and contact address, from <c>GET /internal/offers/{id}</c>.</summary>
    public async Task<InternalOffer> GetOfferAsync(int offerId, CancellationToken cancellationToken) =>
        await http.GetFromJsonAsync<InternalOffer>($"/internal/offers/{offerId}", JsonSerializerOptions.Web, cancellationToken)
        ?? throw new InvalidOperationException($"Offers service returned no data for offer {offerId}.");
}

/// <summary>The fields of the offers service <c>InternalOffer</c> schema that notifications use.</summary>
public sealed record InternalOffer
{
    public int Id { get; init; }
    public required string Title { get; init; }
    public int EmployerId { get; init; }
    public required string EmployerName { get; init; }
    public required string EmployerContactEmail { get; init; }
}
