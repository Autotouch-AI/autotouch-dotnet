using System.Net;
using System.Text;

namespace Autotouch.Tests;

internal sealed record CapturedRequest(
    HttpMethod Method,
    Uri Uri,
    string? Authorization,
    string? Accept,
    string? UserAgent,
    string? Body);

internal sealed class StubHttpMessageHandler : HttpMessageHandler
{
    private readonly Queue<Func<CapturedRequest, HttpResponseMessage>> _responses = new();

    public List<CapturedRequest> Requests { get; } = new();

    public bool IsDisposed { get; private set; }

    public void EnqueueJson(
        string json,
        HttpStatusCode statusCode = HttpStatusCode.OK,
        Dictionary<string, string>? headers = null)
    {
        _responses.Enqueue(_ =>
        {
            var response = new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json"),
            };

            if (headers is not null)
            {
                foreach (var pair in headers)
                {
                    response.Headers.TryAddWithoutValidation(pair.Key, pair.Value);
                }
            }

            return response;
        });
    }

    public void EnqueueText(string text, HttpStatusCode statusCode)
    {
        _responses.Enqueue(_ => new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(text, Encoding.UTF8, "text/plain"),
        });
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var body = request.Content is null
            ? null
            : await request.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

        var captured = new CapturedRequest(
            request.Method,
            request.RequestUri!,
            request.Headers.Authorization?.ToString(),
            request.Headers.Accept.ToString(),
            request.Headers.UserAgent.ToString(),
            body);

        Requests.Add(captured);

        if (_responses.Count == 0)
        {
            throw new InvalidOperationException($"No stubbed response configured for {request.Method} {request.RequestUri}.");
        }

        return _responses.Dequeue()(captured);
    }

    protected override void Dispose(bool disposing)
    {
        IsDisposed = true;
        base.Dispose(disposing);
    }
}
