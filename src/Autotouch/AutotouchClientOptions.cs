namespace Autotouch;

/// <summary>
/// Configuration options for <see cref="AutotouchClient"/>.
/// </summary>
public sealed class AutotouchClientOptions
{
    /// <summary>
    /// Gets or sets the Autotouch Developer API Key.
    /// When omitted or empty, <see cref="AutotouchClient"/> reads the <c>AUTOTOUCH_API_KEY</c> environment variable.
    /// </summary>
    public string? ApiKey { get; set; }

    /// <summary>
    /// Gets or sets the Autotouch REST API base URL. Defaults to <see cref="AutotouchClient.DefaultBaseUrl"/>.
    /// </summary>
    public string? BaseUrl { get; set; }

    /// <summary>
    /// Gets or sets an optional <see cref="HttpClient"/> instance managed by the caller.
    /// When provided, <see cref="AutotouchClient.Dispose"/> does not dispose it.
    /// </summary>
    public HttpClient? HttpClient { get; set; }

    /// <summary>
    /// Gets or sets the HTTP request timeout when <see cref="HttpClient"/> is created internally.
    /// Defaults to 30 seconds.
    /// </summary>
    public TimeSpan? Timeout { get; set; }

    /// <summary>
    /// Gets or sets a custom <c>User-Agent</c> header value sent with requests.
    /// </summary>
    public string? UserAgent { get; set; }
}
