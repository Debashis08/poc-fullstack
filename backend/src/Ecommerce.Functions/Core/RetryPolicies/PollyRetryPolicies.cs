using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Timeout;
using System.Net;

namespace Ecommerce.Functions;

public class PollyRetryPolicies
{
    public static void ConfigureRetry<T>(ResiliencePipelineBuilder<HttpResponseMessage> builder, IServiceProvider services)
    {
        var retryOptions = services.GetRequiredService<IOptions<RetryOptions>>().Value;
        var logger = services.GetRequiredService<ILogger<T>>();

        builder.AddTimeout(new TimeoutStrategyOptions
        {
            Timeout = TimeSpan.FromSeconds(retryOptions.DefaultTimeOutInSeconds),
            OnTimeout = args =>
            {
                logger.LogError($"{args.Context.OperationKey ?? "HTTP Operation"} timed out after {args.Timeout.TotalSeconds} seconds");

                return default;
            }
        })
            .AddRetry(new HttpRetryStrategyOptions
            {
                MaxRetryAttempts = retryOptions.MaxRetryCount,
                Delay = TimeSpan.FromSeconds(retryOptions.DelayinSeconds),
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = true,

                ShouldHandle = args => ValueTask.FromResult(
                    args.Outcome.Result?.StatusCode == HttpStatusCode.Unauthorized || HttpClientResiliencePredicates.IsTransient(args.Outcome)),

                DelayGenerator = args =>
                {
                    if (args.Outcome.Result?.StatusCode == HttpStatusCode.TooManyRequests)
                    {
                        return ValueTask.FromResult<TimeSpan?>(
                            args.Outcome.Result.Headers.RetryAfter?.Delta ?? TimeSpan.FromSeconds(retryOptions.DefaultDelayInRateLimitReplyInSeconds));

                    }
                    return ValueTask.FromResult<TimeSpan?>(null);
                },

                OnRetry = async args =>
                {
                    logger.LogError($"Retry {args.AttemptNumber + 1} after {args.RetryDelay}");
                }
            });
    }
}
