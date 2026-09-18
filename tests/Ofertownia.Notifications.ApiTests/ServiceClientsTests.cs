using Microsoft.Extensions.DependencyInjection;
using Ofertownia.Notifications.ApiTests.Infrastructure;
using Ofertownia.Notifications.Clients;

namespace Ofertownia.Notifications.ApiTests;

public sealed class ServiceClientsTests : ApiTestBase
{
    [Test]
    public async Task Candidates_client_reads_contact_with_address()
    {
        CandidatesApi.GivenContactWithConsent(2001, "karolina.wieczorek.2001@example.test");

        var contact = await Client<CandidatesClient>().GetContactAsync(2001, CancellationToken.None);

        Assert.That(contact, Is.EqualTo(new CandidateContact
        {
            CandidateId = 2001,
            Email = "karolina.wieczorek.2001@example.test",
            ConsentActive = true,
        }));
    }

    [Test]
    public async Task Candidates_client_reads_contact_without_address()
    {
        CandidatesApi.GivenContactWithoutConsent(2003);

        var contact = await Client<CandidatesClient>().GetContactAsync(2003, CancellationToken.None);

        Assert.That(contact.Email, Is.Null);
        Assert.That(contact.ConsentActive, Is.False);
    }

    [Test]
    public async Task Offers_client_reads_offer_with_employer_name_and_contact_address()
    {
        OffersApi.GivenOffer(101, title: "Programista .NET", employerName: "Kotwica Software",
            employerContactEmail: "rekrutacja@kotwica-software.example.test");

        var offer = await Client<OffersClient>().GetOfferAsync(101, CancellationToken.None);

        Assert.That(offer, Is.EqualTo(new InternalOffer
        {
            Id = 101,
            Title = "Programista .NET",
            EmployerId = 1,
            EmployerName = "Kotwica Software",
            EmployerContactEmail = "rekrutacja@kotwica-software.example.test",
        }));
    }

    [Test]
    public void Clients_throw_when_the_other_service_does_not_know_the_resource()
    {
        Assert.That(() => Client<OffersClient>().GetOfferAsync(999, CancellationToken.None),
            Throws.InstanceOf<HttpRequestException>());
        Assert.That(() => Client<CandidatesClient>().GetContactAsync(9999, CancellationToken.None),
            Throws.InstanceOf<HttpRequestException>());
    }

    private TClient Client<TClient>() where TClient : notnull => Factory.Services.GetRequiredService<TClient>();
}
