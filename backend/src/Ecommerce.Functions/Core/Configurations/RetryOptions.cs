using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Functions;
public class RetryOptions
{
    public int DelayinSeconds { get; set; } = 5;
    public int MaxRetryCount { get; set; } = 3;
    public int DefaultDelayInRateLimitReplyInSeconds { get; set; } = 5;
    public int DefaultTimeOutInSeconds { get; set; } = 30;
}
