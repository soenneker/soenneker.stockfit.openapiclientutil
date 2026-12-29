using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.StockFit.HttpClients.Registrars;
using Soenneker.StockFit.OpenApiClientUtil.Abstract;

namespace Soenneker.StockFit.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class StockFitOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="StockFitOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddStockFitOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddStockFitOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IStockFitOpenApiClientUtil, StockFitOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="StockFitOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddStockFitOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddStockFitOpenApiHttpClientAsSingleton()
                .TryAddScoped<IStockFitOpenApiClientUtil, StockFitOpenApiClientUtil>();

        return services;
    }
}
