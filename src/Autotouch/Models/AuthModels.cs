using System.Text.Json;
using System.Text.Json.Serialization;

namespace Autotouch;

/// <summary>
/// Response returned by <see cref="AuthResource.CheckAsync"/> (<c>GET /auth/check</c>).
/// </summary>
public sealed class AuthCheckResponse
{
    /// <summary>
    /// Gets or sets a value indicating whether authentication succeeded.
    /// </summary>
    [JsonPropertyName("ok")]
    public bool Ok { get; set; }

    /// <summary>
    /// Gets or sets the authentication mechanism used (for example, <c>api_key</c>).
    /// </summary>
    [JsonPropertyName("auth_type")]
    public string? AuthType { get; set; }

    /// <summary>
    /// Gets or sets the authenticated user's identifier.
    /// </summary>
    [JsonPropertyName("user_id")]
    public string? UserId { get; set; }

    /// <summary>
    /// Gets or sets the authenticated user's email address.
    /// </summary>
    [JsonPropertyName("email")]
    public string? Email { get; set; }

    /// <summary>
    /// Gets or sets the authenticated workspace's organization identifier.
    /// </summary>
    [JsonPropertyName("organization_id")]
    public string? OrganizationId { get; set; }

    /// <summary>
    /// Gets or sets the Developer API Key identifier.
    /// </summary>
    [JsonPropertyName("api_key_id")]
    public string? ApiKeyId { get; set; }

    /// <summary>
    /// Gets or sets the Developer API Key display name.
    /// </summary>
    [JsonPropertyName("api_key_name")]
    public string? ApiKeyName { get; set; }

    /// <summary>
    /// Gets or sets the scopes granted to the API key.
    /// </summary>
    [JsonPropertyName("granted_scopes")]
    public List<string>? GrantedScopes { get; set; }

    /// <summary>
    /// Gets or sets any sales scopes missing from the API key.
    /// </summary>
    [JsonPropertyName("missing_sales_scopes")]
    public List<string>? MissingSalesScopes { get; set; }

    /// <summary>
    /// Gets or sets additional fields returned by the API.
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}
