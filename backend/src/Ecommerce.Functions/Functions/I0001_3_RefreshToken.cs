using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Ecommerce.Functions.Functions;

public class I0001_3_RefreshToken
{
    private readonly ILogger<I0001_3_RefreshToken> _logger;

    public I0001_3_RefreshToken(ILogger<I0001_3_RefreshToken> logger)
    {
        _logger = logger;
    }

    [Function("RefreshToken")]
    public async Task<HttpResponseData> ProcessRefreshToken([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData request)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        var response = new HttpResponseMessage()
        {
            StatusCode = HttpStatusCode.OK
        };

        return await CoreUtils.ToHttpResponseDataAsync(request, response).ConfigureAwait(false);
    }
}