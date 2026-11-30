using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Ecommerce.Functions;

public class SfscToken
{
    public HttpStatusCode Status { get; set; } = default!;
    public string AccessToken { get; set; } = default!;
    public long ExpirationTime { get; set; } = default!;
}
