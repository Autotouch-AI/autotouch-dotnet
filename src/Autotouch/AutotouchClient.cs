using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Autotouch;

/// <summary>
/// Client for the Autotouch AI REST API.
/// </summary>
public sealed class AutotouchClient : IDisposable
{
    /// <summary>
    /// The default Autotouch REST API base URL.
    /// </summary>
    public const string DefaultBaseUrl = "https://app.autotouch.ai/api";

    /// <summary>
    /// The environment variable read when no explicit API key is supplied.
    /// </summary>
    public const string ApiKeyEnvironmentVariable = "AUTOTOUCH_API_KEY";

    /// <summary>
    /// The default SDK <c>User-Agent</c> header value.
    /// </summary>
    public const string DefaultUserAgent = "autotouch-dotnet/0.1.0";

    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);

    private readonly HttpClient _httpClient;
    private readonly bool _ownsHttpClient;
    private readonly string _apiKey;
    private readonly string _baseUrl;
    private readonly string _userAgent;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="AutotouchClient"/> class.
    /// </summary>
    /// <param name="apiKey">
    /// Your Autotouch Developer API Key. If null or empty, reads the <c>AUTOTOUCH_API_KEY</c> environment variable.
    /// </param>
    /// <param name="baseUrl">Optional API base URL. Defaults to <see cref="DefaultBaseUrl"/>.</param>
    /// <param name="httpClient">
    /// Optional <see cref="HttpClient"/> managed by the caller. When provided, it is not disposed by <see cref="Dispose"/>.
    /// </param>
    /// <param name="timeout">Optional request timeout applied when creating an internal <see cref="HttpClient"/>.</param>
    /// <param name="userAgent">Optional <c>User-Agent</c> header value.</param>
    /// <exception cref="AutotouchAuthException">Thrown when no API key is provided and <c>AUTOTOUCH_API_KEY</c> is not set.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="baseUrl"/> is not a valid absolute HTTP(S) URI.</exception>
    public AutotouchClient(
        string? apiKey = null,
        string? baseUrl = null,
        HttpClient? httpClient = null,
        TimeSpan? timeout = null,
        string? userAgent = null)
        : this(new AutotouchClientOptions
        {
            ApiKey = apiKey,
            BaseUrl = baseUrl,
            HttpClient = httpClient,
            Timeout = timeout,
            UserAgent = userAgent,
        })
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AutotouchClient"/> class from an options instance.
    /// </summary>
    /// <param name="options">Client configuration options.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="options"/> is null.</exception>
    /// <exception cref="AutotouchAuthException">Thrown when no API key is provided and <c>AUTOTOUCH_API_KEY</c> is not set.</exception>
    /// <exception cref="ArgumentException">Thrown when <see cref="AutotouchClientOptions.BaseUrl"/> is not a valid absolute HTTP(S) URI.</exception>
    public AutotouchClient(AutotouchClientOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var resolvedKey = string.IsNullOrWhiteSpace(options.ApiKey)
            ? Environment.GetEnvironmentVariable(ApiKeyEnvironmentVariable)
            : options.ApiKey;

        if (string.IsNullOrWhiteSpace(resolvedKey))
        {
            throw new AutotouchAuthException(
                $"Autotouch API key is required. Pass an apiKey or set the {ApiKeyEnvironmentVariable} environment variable.");
        }

        _apiKey = resolvedKey.Trim();

        var resolvedBaseUrl = string.IsNullOrWhiteSpace(options.BaseUrl)
            ? DefaultBaseUrl
            : options.BaseUrl.Trim();

        resolvedBaseUrl = resolvedBaseUrl.TrimEnd('/');
        if (!Uri.TryCreate(resolvedBaseUrl, UriKind.Absolute, out var parsedUri)
            || (parsedUri.Scheme != Uri.UriSchemeHttp && parsedUri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException($"Base URL '{resolvedBaseUrl}' must be a valid absolute http or https URI.", nameof(options));
        }

        _baseUrl = resolvedBaseUrl;
        _userAgent = string.IsNullOrWhiteSpace(options.UserAgent)
            ? DefaultUserAgent
            : options.UserAgent.Trim();

        if (options.HttpClient is not null)
        {
            _httpClient = options.HttpClient;
            _ownsHttpClient = false;
        }
        else
        {
            _httpClient = new HttpClient
            {
                Timeout = options.Timeout ?? DefaultTimeout,
            };
            _ownsHttpClient = true;
        }

        Auth = new AuthResource(this);
        Leads = new LeadsResource(this);
        Companies = new CompaniesResource(this);
    }

    /// <summary>
    /// Creates an <see cref="AutotouchClient"/> using the <c>AUTOTOUCH_API_KEY</c> environment variable.
    /// </summary>
    /// <param name="baseUrl">Optional API base URL. Defaults to <see cref="DefaultBaseUrl"/>.</param>
    /// <param name="httpClient">Optional caller-managed <see cref="HttpClient"/>.</param>
    /// <param name="timeout">Optional timeout when creating an internal <see cref="HttpClient"/>.</param>
    /// <returns>A configured <see cref="AutotouchClient"/>.</returns>
    public static AutotouchClient FromEnvironment(
        string? baseUrl = null,
        HttpClient? httpClient = null,
        TimeSpan? timeout = null) =>
        new(apiKey: null, baseUrl: baseUrl, httpClient: httpClient, timeout: timeout);

    /// <summary>
    /// Gets the authentication resource (<c>/auth/*</c>).
    /// </summary>
    public AuthResource Auth { get; }

    /// <summary>
    /// Gets the leads resource (<c>/leads/*</c>).
    /// </summary>
    public LeadsResource Leads { get; }

    /// <summary>
    /// Gets the companies resource (<c>/companies/*</c>).
    /// </summary>
    public CompaniesResource Companies { get; }

    /// <summary>
    /// Gets the normalized API base URL used by this client.
    /// </summary>
    public string BaseUrl => _baseUrl;

    /// <summary>
    /// Disposes the underlying <see cref="HttpClient"/> if it was created by this instance.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        if (_ownsHttpClient)
        {
            _httpClient.Dispose();
        }
    }

    internal async Task<TResponse> SendAsync<TResponse>(
        HttpMethod method,
        string path,
        object? payload,
        CancellationToken cancellationToken)
        where TResponse : class, new()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        var normalizedPath = path.StartsWith('/') ? path : "/" + path;
        var requestUri = new Uri(_baseUrl + normalizedPath, UriKind.Absolute);

        using var request = new HttpRequestMessage(method, requestUri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.TryAddWithoutValidation("User-Agent", _userAgent);

        if (payload is not null)
        {
            var json = JsonSerializer.Serialize(payload, AutotouchJsonSerializerOptions.Default);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        var rawBody = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            throw CreateApiException(response, rawBody);
        }

        if (string.IsNullOrWhiteSpace(rawBody))
        {
            return new TResponse();
        }

        try
        {
            var result = JsonSerializer.Deserialize<TResponse>(rawBody, AutotouchJsonSerializerOptions.Default);
            if (result is null)
            {
                throw new AutotouchException($"Failed to deserialize response from {method} {normalizedPath} into {typeof(TResponse).Name}.");
            }

            return result;
        }
        catch (JsonException ex)
        {
            throw new AutotouchException(
                $"Failed to parse JSON response from {method} {normalizedPath}: {ex.Message}",
                ex);
        }
    }

    private static AutotouchApiException CreateApiException(HttpResponseMessage response, string rawBody)
    {
        JsonElement? parsedPayload = null;
        if (!string.IsNullOrWhiteSpace(rawBody))
        {
            try
            {
                using var doc = JsonDocument.Parse(rawBody);
                parsedPayload = doc.RootElement.Clone();
            }
            catch (JsonException)
            {
                // Keep rawBody as fallback when the server returns non-JSON error text.
            }
        }

        string? requestId = null;
        if (response.Headers.TryGetValues("x-request-id", out var values))
        {
            requestId = values.FirstOrDefault();
        }

        var message = AutotouchApiException.FormatMessage(
            response.StatusCode,
            response.ReasonPhrase,
            parsedPayload,
            rawBody);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return new AutotouchAuthException(
                message,
                response.StatusCode,
                rawBody,
                requestId,
                parsedPayload);
        }

        return new AutotouchApiException(
            message,
            response.StatusCode,
            rawBody,
            requestId,
            parsedPayload);
    }
}
