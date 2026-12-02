using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Polly.Timeout;
using System.Net;

namespace Ecommerce.Functions.Functions;

public class I0000_1_PocFuncTestRetryLogic
{
    private readonly ILogger<I0000_1_PocFuncTestRetryLogic> _logger;
    private readonly ISfscTokenService _sfscTokenService;

    public I0000_1_PocFuncTestRetryLogic(ILogger<I0000_1_PocFuncTestRetryLogic> logger, ISfscTokenService sfscTokenService)
    {
        _logger = logger;
        _sfscTokenService = sfscTokenService;
    }

    [Function("PocFuncTestRetryLogic")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequest req, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation($"retry func started");

            var uri = "http://localhost:7048/api/MockHttpResponse";

            var response = await _sfscTokenService.PostSfsc(uri, cancellationToken).ConfigureAwait(false);
            var content = response.Content is not null ? await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false) : string.Empty;

            return new ObjectResult(new
            {
                statusCode = (int)response.StatusCode,
                content
            })
            {
                StatusCode = (int)response.StatusCode
            };
        }
        catch (TimeoutRejectedException ex)
        {
            _logger.LogWarning(ex, "Downstream SFSC call timed out after retries.");

            return new ObjectResult(new
            {
                error = "The downstream service did not respond in time."
            })
            {
                StatusCode = StatusCodes.Status504GatewayTimeout
            };
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Downstream SFSC call failed.");

            return new ObjectResult(new
            { 
                error = "Failed to communicate with the downstream service." 
            })
            {
                StatusCode = StatusCodes.Status502BadGateway
            };
        }
    }
}