using Soenneker.StockFit.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.StockFit.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface IStockFitOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached StockFit client.</summary>
    ValueTask<StockFitOpenApiClient> Get(CancellationToken cancellationToken = default);
}
