namespace Ofertownia.Notifications.Api.Http;

public static class ServiceClientExtensions
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    /// <summary>Typed <see cref="HttpClient"/> for another Ofertownia service with the base URL from <c>Services:{name}</c>.</summary>
    public static IHttpClientBuilder AddServiceClient<TClient>(this IServiceCollection services, string name)
        where TClient : class =>
        services.AddHttpClient<TClient>((sp, client) =>
        {
            var baseUrl = sp.GetRequiredService<IConfiguration>()[$"Services:{name}"]
                ?? throw new InvalidOperationException($"Services:{name} is not configured.");
            client.BaseAddress = new Uri(baseUrl);
            client.Timeout = Timeout;
        });
}
