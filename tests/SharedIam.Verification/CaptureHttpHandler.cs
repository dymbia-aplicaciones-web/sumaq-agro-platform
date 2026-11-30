using System.Net;

namespace SharedIam.Verification;

internal sealed class CaptureHttpHandler : HttpMessageHandler
{
    public string? Payload { get; private set; }
    public Uri? Uri { get; private set; }
    public string? ApiKey { get; private set; }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Uri = request.RequestUri;
        ApiKey = request.Headers.GetValues("api-key").Single();
        Payload = await request.Content!.ReadAsStringAsync(cancellationToken);
        return new HttpResponseMessage(HttpStatusCode.Created);
    }
}
