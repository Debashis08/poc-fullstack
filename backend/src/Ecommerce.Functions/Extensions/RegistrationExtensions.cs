using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;
using System.Net.Mime;

namespace Ecommerce.Functions;

public static class RegistrationExtensions
{
    public static IServiceCollection AddSfscTokenService(this IServiceCollection services)
    {
        services.AddHttpClient<ISfscTokenService, SfscTokenService>(client =>
        {
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));
        })
            .AddResilienceHandler("sfsctokenserviceretry", (builder, context) =>
            PollyRetryPolicies.ConfigureRetry<ISfscTokenService>(builder, context.ServiceProvider));

        return services;
    }
}
