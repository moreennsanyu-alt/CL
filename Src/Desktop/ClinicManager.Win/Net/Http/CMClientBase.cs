namespace ClinicManager.Win.Net.Http;

public abstract class CMClientBase
{
    protected Task<HttpRequestMessage> CreateHttpRequestMessageAsync(
        CancellationToken cancellationToken)
        => Task.FromResult(new HttpRequestMessage());
}
