using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace Ecommerce.Functions;

public class SfscTokenService : ISfscTokenService
{
    private readonly ILogger<SfscTokenService> _logger;
    private readonly HttpClient _httpClient;


    public SfscTokenService(ILogger<SfscTokenService> logger, HttpClient httpClient)
    {
        _logger = logger;
        _httpClient = httpClient;
    }

    public async Task<HttpResponseMessage> PostSfsc(string uri, CancellationToken cancellationToken)
    {
        var result = await _httpClient.PostAsJsonAsync(uri, new { }, cancellationToken).ConfigureAwait(false);

        if (!result.IsSuccessStatusCode)
        {
            _logger.LogError("error in api call");
        }

        return result;
    }
}
