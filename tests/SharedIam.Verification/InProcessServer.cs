using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;

namespace SharedIam.Verification;

// Runs the real ASP.NET Core request pipeline without sockets, MySQL or a test-host package.
internal sealed class InProcessServer : IServer
{
    private Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _send = null!;
    public IFeatureCollection Features { get; } = new FeatureCollection();

    public InProcessServer() => Features.Set<IServerAddressesFeature>(new ServerAddressesFeature());

    public Task StartAsync<TContext>(IHttpApplication<TContext> application, CancellationToken cancellationToken)
        where TContext : notnull
    {
        _send = async (message, ct) =>
        {
            using var input = new MemoryStream();
            if (message.Content is not null) await message.Content.CopyToAsync(input, ct);
            input.Position = 0;
            using var output = new MemoryStream();
            var request = new HttpRequestFeature
            {
                Method = message.Method.Method,
                Scheme = message.RequestUri!.Scheme,
                Path = message.RequestUri.AbsolutePath,
                QueryString = message.RequestUri.Query,
                RawTarget = message.RequestUri.PathAndQuery,
                Protocol = "HTTP/1.1",
                Body = input,
                Headers = new HeaderDictionary()
            };
            request.Headers.Host = message.RequestUri.Authority;
            foreach (var h in message.Headers) request.Headers[h.Key] = h.Value.ToArray();
            if (message.Content is not null)
            {
                foreach (var h in message.Content.Headers) request.Headers[h.Key] = h.Value.ToArray();
                request.Headers.ContentLength = input.Length;
            }
            var response = new HttpResponseFeature();
            var body = new StreamResponseBodyFeature(output);
            var features = new FeatureCollection();
            features.Set<IHttpRequestFeature>(request);
            features.Set<IHttpRequestBodyDetectionFeature>(new BodyDetection(input.Length > 0));
            features.Set<IHttpResponseFeature>(response);
            features.Set<IHttpResponseBodyFeature>(body);
            var context = application.CreateContext(features);
            Exception? error = null;
            try
            {
                await application.ProcessRequestAsync(context);
                await body.CompleteAsync();
                var result = new HttpResponseMessage((System.Net.HttpStatusCode)response.StatusCode)
                {
                    Content = new ByteArrayContent(output.ToArray()),
                    RequestMessage = message
                };
                foreach (var h in response.Headers)
                    if (!result.Headers.TryAddWithoutValidation(h.Key, h.Value.ToArray()))
                        result.Content.Headers.TryAddWithoutValidation(h.Key, h.Value.ToArray());
                return result;
            }
            catch (Exception ex) { error = ex; throw; }
            finally { application.DisposeContext(context, error); }
        };
        return Task.CompletedTask;
    }

    public HttpClient CreateClient() => new(new Handler(this)) { BaseAddress = new Uri("http://localhost") };
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    public void Dispose() { }

    private sealed class BodyDetection(bool canHaveBody) : IHttpRequestBodyDetectionFeature
    {
        public bool CanHaveBody => canHaveBody;
    }

    private sealed class Handler(InProcessServer server) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            server._send(request, cancellationToken);
    }
}
