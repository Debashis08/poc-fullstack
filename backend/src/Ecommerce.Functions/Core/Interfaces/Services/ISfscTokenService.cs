namespace Ecommerce.Functions;

public interface ISfscTokenService
{
    public Task<HttpResponseMessage> PostSfsc(string uri, CancellationToken cancellationToken);
}
