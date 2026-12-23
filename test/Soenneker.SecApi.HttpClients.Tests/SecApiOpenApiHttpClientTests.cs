using Soenneker.SecApi.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.SecApi.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class SecApiOpenApiHttpClientTests : HostedUnitTest
{
    private readonly ISecApiOpenApiHttpClient _httpclient;

    public SecApiOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<ISecApiOpenApiHttpClient>(true);
    }

    [Test]
    public void Default()
    {

    }
}
