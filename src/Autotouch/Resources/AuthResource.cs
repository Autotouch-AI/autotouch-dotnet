namespace Autotouch;

/// <summary>
/// Provides authentication verification endpoints (<c>/auth/*</c>).
/// </summary>
public sealed class AuthResource
{
    private readonly AutotouchClient _client;

    internal AuthResource(AutotouchClient client)
    {
        _client = client;
    }

    /// <summary>
    /// Verifies the configured Developer API Key via <c>GET /auth/check</c> and returns
    /// the authenticated user, organization, and granted scopes.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the HTTP request.</param>
    /// <returns>The authentication check response.</returns>
    public Task<AuthCheckResponse> CheckAsync(CancellationToken cancellationToken = default) =>
        _client.SendAsync<AuthCheckResponse>(HttpMethod.Get, "/auth/check", payload: null, cancellationToken);
}
