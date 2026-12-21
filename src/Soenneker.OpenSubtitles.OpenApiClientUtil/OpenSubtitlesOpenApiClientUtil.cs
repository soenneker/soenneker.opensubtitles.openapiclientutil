using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.OpenSubtitles.HttpClients.Abstract;
using Soenneker.OpenSubtitles.OpenApiClient;
using Soenneker.OpenSubtitles.OpenApiClientUtil.Abstract;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.OpenSubtitles.OpenApiClientUtil;

/// <inheritdoc cref="IOpenSubtitlesOpenApiClientUtil" />
public sealed class OpenSubtitlesOpenApiClientUtil : IOpenSubtitlesOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<OpenSubtitlesOpenApiClient> _client;

    public OpenSubtitlesOpenApiClientUtil(IOpenSubtitlesOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<OpenSubtitlesOpenApiClient>(httpClientUtil, static async (state, token) =>
        {
            var clientProvider = (IOpenSubtitlesOpenApiHttpClient)state;
            HttpClient httpClient = await clientProvider.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient);

            return new OpenSubtitlesOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<OpenSubtitlesOpenApiClient> Get(CancellationToken cancellationToken = default)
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
