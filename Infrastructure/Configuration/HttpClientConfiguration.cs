using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Extensions.Http;
using TecnomBoxesApi.Application.Interfaces;
using TecnomBoxesApi.Infrastructure.Services;

namespace TecnomBoxesApi.Infrastructure.Configuration;

public static class HttpClientConfiguration
{
    public static IServiceCollection AddTecnomHttpClient(this IServiceCollection services)
    {
        var retryPolicy = HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    Console.WriteLine($"Retry {retryCount} for {context.OperationKey} after {timespan}s");
                });

        services.AddHttpClient<ITecnomApiClient, TecnomApiClient>(client =>
        {
            client.BaseAddress = new Uri("https://dev.tecnomcrm.com");
            client.Timeout = TimeSpan.FromSeconds(30);
            client.DefaultRequestHeaders.Add("User-Agent", "TecnomBoxesApi/1.0");
        })
        .AddPolicyHandler(retryPolicy);

        return services;
    }
}