using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.StockFit.HttpClients.Abstract;
using Soenneker.StockFit.OpenApiClientUtil.Abstract;
using Soenneker.StockFit.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.StockFit.OpenApiClientUtil;

public sealed class StockFitOpenApiClientUtil : IStockFitOpenApiClientUtil
{
    private readonly AsyncSingleton<StockFitOpenApiClient> _client;

    public StockFitOpenApiClientUtil(IStockFitOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<StockFitOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new StockFitOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<StockFitOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
