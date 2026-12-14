using System.Net;
using System.Text.Json;

namespace Autotouch;

/// <summary>
/// Base exception for all errors raised by the Autotouch AI .NET SDK.
/// </summary>
public class AutotouchException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AutotouchException"/> class.
    /// </summary>
    /// <param name="message">A human-readable error message.</param>
    public AutotouchException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AutotouchException"/> class with an inner exception.
    /// </summary>
    /// <param name="message">A human-readable error message.</param>
    /// <param name="innerException">The underlying exception that caused this error.</param>
    public AutotouchException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }
}

/// <summary>
/// Exception thrown when the Autotouch API returns a non-success HTTP response.
/// </summary>
public class AutotouchApiException : AutotouchException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AutotouchApiException"/> class.
    /// </summary>
    /// <param name="message">A human-readable error message.</param>
    /// <param name="statusCode">The HTTP status code returned by the API.</param>
    /// <param name="responseBody">The raw response body, if available.</param>
    /// <param name="requestId">The server request ID from response headers, if present.</param>
    /// <param name="errorPayload">The parsed JSON error payload, if the response body was valid JSON.</param>
    /// <param name="innerException">The underlying exception, if any.</param>
    public AutotouchApiException(
        string message,
        HttpStatusCode statusCode,
        string? responseBody = null,
        string? requestId = null,
        JsonElement? errorPayload = null,
        Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        ResponseBody = responseBody;
        RequestId = requestId;
        ErrorPayload = errorPayload;
    }

    /// <summary>
    /// Gets the HTTP status code returned by the Autotouch API.
    /// </summary>
    public HttpStatusCode StatusCode { get; }

    /// <summary>
    /// Gets the raw HTTP response body, if available.
    /// </summary>
    public string? ResponseBody { get; }

    /// <summary>
    /// Gets the server request identifier from the <c>x-request-id</c> header, if present.
    /// </summary>
    public string? RequestId { get; }

    /// <summary>
    /// Gets the parsed JSON error payload, if the response body was valid JSON.
    /// </summary>
    public JsonElement? ErrorPayload { get; }

    /// <summary>
    /// Gets a value indicating whether the error represents an authentication or authorization failure (401 or 403).
    /// </summary>
    public bool IsAuthError => StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden;

    /// <summary>
    /// Gets a value indicating whether the requested resource was not found (404).
    /// </summary>
    public bool IsNotFound => StatusCode == HttpStatusCode.NotFound;

    /// <summary>
    /// Gets a value indicating whether the request was rate-limited (429).
    /// </summary>
    public bool IsRateLimited => StatusCode == HttpStatusCode.TooManyRequests;

    internal static string FormatMessage(HttpStatusCode statusCode, string? reasonPhrase, JsonElement? payload, string? rawBody)
    {
        var code = (int)statusCode;
        var detail = ExtractErrorDetail(payload, rawBody);
        if (!string.IsNullOrWhiteSpace(detail))
        {
            return $"Autotouch API error ({code}): {detail}";
        }

        var suffix = string.IsNullOrWhiteSpace(reasonPhrase) ? string.Empty : $" {reasonPhrase.Trim()}";
        return $"Autotouch API error ({code}{suffix})";
    }

    private static string? ExtractErrorDetail(JsonElement? payload, string? rawBody)
    {
        if (payload is { ValueKind: JsonValueKind.Object } obj)
        {
            if (obj.TryGetProperty("detail", out var detailEl))
            {
                if (detailEl.ValueKind == JsonValueKind.String)
                {
                    var text = detailEl.GetString()?.Trim();
                    if (!string.IsNullOrEmpty(text))
                    {
                        return text;
                    }
                }
                else if (detailEl.ValueKind == JsonValueKind.Array)
                {
                    var parts = new List<string>();
                    foreach (var item in detailEl.EnumerateArray())
                    {
                        if (item.ValueKind == JsonValueKind.String)
                        {
                            var text = item.GetString()?.Trim();
                            if (!string.IsNullOrEmpty(text))
                            {
                                parts.Add(text);
                            }
                        }
                        else if (item.ValueKind == JsonValueKind.Object)
                        {
                            string? msg = null;
                            if (item.TryGetProperty("msg", out var msgEl) && msgEl.ValueKind == JsonValueKind.String)
                            {
                                msg = msgEl.GetString()?.Trim();
                            }

                            string? loc = null;
                            if (item.TryGetProperty("loc", out var locEl) && locEl.ValueKind == JsonValueKind.Array)
                            {
                                var locParts = new List<string>();
                                foreach (var segment in locEl.EnumerateArray())
                                {
                                    var value = segment.ValueKind == JsonValueKind.String
                                        ? segment.GetString()
                                        : segment.GetRawText();
                                    if (!string.IsNullOrEmpty(value))
                                    {
                                        locParts.Add(value);
                                    }
                                }

                                if (locParts.Count > 0)
                                {
                                    loc = string.Join(".", locParts);
                                }
                            }

                            if (!string.IsNullOrEmpty(loc) && !string.IsNullOrEmpty(msg))
                            {
                                parts.Add($"{loc}: {msg}");
                            }
                            else if (!string.IsNullOrEmpty(msg))
                            {
                                parts.Add(msg);
                            }
                        }
                    }

                    if (parts.Count > 0)
                    {
                        return string.Join("; ", parts);
                    }
                }
            }

            if (obj.TryGetProperty("message", out var messageEl) && messageEl.ValueKind == JsonValueKind.String)
            {
                var text = messageEl.GetString()?.Trim();
                if (!string.IsNullOrEmpty(text))
                {
                    return text;
                }
            }

            if (obj.TryGetProperty("error", out var errorEl) && errorEl.ValueKind == JsonValueKind.String)
            {
                var text = errorEl.GetString()?.Trim();
                if (!string.IsNullOrEmpty(text))
                {
                    return text;
                }
            }
        }
        else if (payload is { ValueKind: JsonValueKind.String } str)
        {
            var text = str.GetString()?.Trim();
            if (!string.IsNullOrEmpty(text))
            {
                return text;
            }
        }

        if (!string.IsNullOrWhiteSpace(rawBody))
        {
            return rawBody.Trim();
        }

        return null;
    }
}

/// <summary>
/// Exception thrown when authentication fails due to a missing API key or an HTTP 401 Unauthorized response.
/// </summary>
public class AutotouchAuthException : AutotouchApiException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AutotouchAuthException"/> class.
    /// </summary>
    /// <param name="message">A human-readable authentication error message.</param>
    /// <param name="statusCode">The HTTP status code (defaults to <see cref="HttpStatusCode.Unauthorized"/>).</param>
    /// <param name="responseBody">The raw response body, if available.</param>
    /// <param name="requestId">The server request ID from response headers, if present.</param>
    /// <param name="errorPayload">The parsed JSON error payload, if available.</param>
    /// <param name="innerException">The underlying exception, if any.</param>
    public AutotouchAuthException(
        string message,
        HttpStatusCode statusCode = HttpStatusCode.Unauthorized,
        string? responseBody = null,
        string? requestId = null,
        JsonElement? errorPayload = null,
        Exception? innerException = null)
        : base(message, statusCode, responseBody, requestId, errorPayload, innerException)
    {
    }
}
