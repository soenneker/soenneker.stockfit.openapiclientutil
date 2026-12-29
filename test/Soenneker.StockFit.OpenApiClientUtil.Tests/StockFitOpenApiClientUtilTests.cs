using System.Threading.Tasks;
using Soenneker.StockFit.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.StockFit.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class StockFitOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IStockFitOpenApiClientUtil _openapiclientutil;

    public StockFitOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IStockFitOpenApiClientUtil>(true);
    }

    [Test]
    public async Task UsesConfiguredBaseUrl()
    {
        var client = await _openapiclientutil.Get();
        var request = client.Api.Company.Details.ToGetRequestInformation(x => x.QueryParameters.Symbol = "AAPL");
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://example.invalid/proxy/api/company/details?symbol=AAPL");
        await Assert.That(ReferenceEquals(client, await _openapiclientutil.Get())).IsTrue();
    }
}
