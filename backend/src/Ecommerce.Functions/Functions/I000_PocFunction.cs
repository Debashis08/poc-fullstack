using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using ZiggyCreatures.Caching.Fusion;

namespace Ecommerce.Functions.Functions;

public class I000_PocFunction
{
    private readonly ILogger<I000_PocFunction> _logger;
    private readonly IFusionCache _fusionCache;

    public I000_PocFunction(ILogger<I000_PocFunction> logger, IFusionCache fusionCache)
    {
        _logger = logger;
        _fusionCache = fusionCache;
    }

    [Function("PocFunction")]
    public async Task<HttpResponseData> ProcessRequest([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"PocFunction - started");

        var cacheKey = "SFSC_TOKEN";
        var response = await _fusionCache.TryGetAsync<SfscToken>(cacheKey).ConfigureAwait(false);

        if(response.HasValue)
        {
            _logger.LogInformation($"cache hit");
            var token = response.Value;
            var result = JsonSerializer.Serialize(token);

            var responseMessage1 = new HttpResponseMessage()
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new StringContent(result)
            };

            return await CoreUtils.ToHttpResponseDataAsync(req, responseMessage1).ConfigureAwait(false);
        }
        else
        {
            _logger.LogError($"cache miss");
            _logger.LogInformation($"Setting cache");
            await _fusionCache.GetOrSetAsync<SfscToken>(cacheKey, async (ctx, ct) =>
            {
                var token = await GetSfscToken(ct).ConfigureAwait(false);
                ctx.Options.SetDuration(TimeSpan.FromSeconds(5));

                return token;
            }, token: cancellationToken);
        }

        var responseMessage2 = new HttpResponseMessage()
        {
            StatusCode = System.Net.HttpStatusCode.BadRequest,
            Content = new StringContent("Cache not found")
        };

        return await CoreUtils.ToHttpResponseDataAsync(req, responseMessage2).ConfigureAwait(false);
    }

    private async Task<SfscToken> GetSfscToken(CancellationToken cancellationToken)
    {
        return new SfscToken()
        {
            Status= System.Net.HttpStatusCode.OK,
            AccessToken = "token1234",
            ExpirationTime = 30
        };
    }
}