using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.SecApi.HttpClients.Abstract;

/// <summary>
/// Provides a cached HTTP client authenticated with the SecApi:ApiKey configuration value.
/// </summary>
public interface ISecApiOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the HTTP client for SEC API requests.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}

