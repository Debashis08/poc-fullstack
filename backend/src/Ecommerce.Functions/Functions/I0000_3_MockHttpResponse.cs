using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Http.Json;

namespace Ecommerce.Functions.Functions;

public class I0000_3_MockHttpResponse
{
    private readonly ILogger<I0000_3_MockHttpResponse> _logger;

    public I0000_3_MockHttpResponse(ILogger<I0000_3_MockHttpResponse> logger)
    {
        _logger = logger;
    }

    [Function("MockHttpResponse")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");

        return new UnauthorizedObjectResult(new { message = "unauthorised" });
    }
}