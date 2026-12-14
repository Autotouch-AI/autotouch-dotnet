using System.Text.Json;
using System.Text.Json.Serialization;

namespace Autotouch;

/// <summary>
/// Represents a company record returned by the Autotouch API.
/// </summary>
public sealed class Company : IJsonOnDeserialized
{
    /// <summary>
    /// Gets or sets the company identifier.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// Gets or sets the company name.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the company website domain.
    /// </summary>
    [JsonPropertyName("domain")]
    public string? Domain { get; set; }

    /// <summary>
    /// Gets or sets the company industry.
    /// </summary>
    [JsonPropertyName("industry")]
    public string? Industry { get; set; }

    /// <summary>
    /// Gets or sets the company employee count as a string.
    /// </summary>
    [JsonPropertyName("employee_count")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? EmployeeCount { get; set; }

    /// <summary>
    /// Gets or sets the company phone number.
    /// </summary>
    [JsonPropertyName("phone")]
    public string? Phone { get; set; }

    /// <summary>
    /// Gets or sets the company LinkedIn URL.
    /// </summary>
    [JsonPropertyName("linkedin_url")]
    public string? LinkedInUrl { get; set; }

    /// <summary>
    /// Gets or sets the company location summary.
    /// </summary>
    [JsonPropertyName("location")]
    public string? Location { get; set; }

    /// <summary>
    /// Gets or sets the company city.
    /// </summary>
    [JsonPropertyName("city")]
    public string? City { get; set; }

    /// <summary>
    /// Gets or sets the company state or region.
    /// </summary>
    [JsonPropertyName("state")]
    public string? State { get; set; }

    /// <summary>
    /// Gets or sets the company country.
    /// </summary>
    [JsonPropertyName("country")]
    public string? Country { get; set; }

    /// <summary>
    /// Gets or sets the company postal or ZIP code.
    /// </summary>
    [JsonPropertyName("zip_code")]
    public string? ZipCode { get; set; }

    /// <summary>
    /// Gets or sets the company timezone.
    /// </summary>
    [JsonPropertyName("timezone")]
    public string? Timezone { get; set; }

    /// <summary>
    /// Gets or sets workspace custom fields attached to the company.
    /// </summary>
    [JsonPropertyName("custom_fields")]
    public Dictionary<string, JsonElement>? CustomFields { get; set; }

    /// <summary>
    /// Gets or sets the creation timestamp.
    /// </summary>
    [JsonPropertyName("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the last update timestamp.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>
    /// Gets or sets additional workspace-specific or future fields returned by the API.
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }

    void IJsonOnDeserialized.OnDeserialized()
    {
        if (string.IsNullOrWhiteSpace(Id)
            && AdditionalData is not null
            && AdditionalData.TryGetValue("_id", out var idElement)
            && idElement.ValueKind == JsonValueKind.String)
        {
            Id = idElement.GetString();
        }
    }
}

/// <summary>
/// Request payload for creating a company via <c>POST /companies/</c>.
/// <see cref="EmployeeCount"/> is serialized as a string as required by the Autotouch REST API.
/// </summary>
public sealed class CreateCompanyRequest
{
    /// <summary>
    /// Gets or sets the company name.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the company website domain.
    /// </summary>
    public string? Domain { get; set; }

    /// <summary>
    /// Gets or sets the company industry.
    /// </summary>
    public string? Industry { get; set; }

    /// <summary>
    /// Gets or sets the employee count as a string (for example, <c>"120"</c> or <c>"51-200"</c>).
    /// </summary>
    public string? EmployeeCount { get; set; }

    /// <summary>
    /// Gets or sets the company phone number.
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// Gets or sets the company LinkedIn URL.
    /// </summary>
    public string? LinkedInUrl { get; set; }

    /// <summary>
    /// Gets or sets the company location summary.
    /// </summary>
    public string? Location { get; set; }

    /// <summary>
    /// Gets or sets the company city.
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// Gets or sets the company state or region.
    /// </summary>
    public string? State { get; set; }

    /// <summary>
    /// Gets or sets the company country.
    /// </summary>
    public string? Country { get; set; }

    /// <summary>
    /// Gets or sets the company postal or ZIP code.
    /// </summary>
    public string? ZipCode { get; set; }

    /// <summary>
    /// Gets or sets the company timezone.
    /// </summary>
    public string? Timezone { get; set; }

    /// <summary>
    /// Gets or sets custom fields to set on the company.
    /// </summary>
    public Dictionary<string, object?>? CustomFields { get; set; }

    /// <summary>
    /// Gets or sets any additional top-level JSON fields to include in the request body.
    /// </summary>
    public Dictionary<string, object?>? Extra { get; set; }

    internal Dictionary<string, object?> ToPayload()
    {
        var body = new Dictionary<string, object?>();
        PayloadHelpers.SetIfNonEmpty(body, "name", Name);
        PayloadHelpers.SetIfNonEmpty(body, "domain", Domain);
        PayloadHelpers.SetIfNonEmpty(body, "industry", Industry);
        PayloadHelpers.SetIfNonEmpty(body, "employee_count", EmployeeCount);
        PayloadHelpers.SetIfNonEmpty(body, "phone", Phone);
        PayloadHelpers.SetIfNonEmpty(body, "linkedin_url", LinkedInUrl);
        PayloadHelpers.SetIfNonEmpty(body, "location", Location);
        PayloadHelpers.SetIfNonEmpty(body, "city", City);
        PayloadHelpers.SetIfNonEmpty(body, "state", State);
        PayloadHelpers.SetIfNonEmpty(body, "country", Country);
        PayloadHelpers.SetIfNonEmpty(body, "zip_code", ZipCode);
        PayloadHelpers.SetIfNonEmpty(body, "timezone", Timezone);
        if (CustomFields is not null)
        {
            body["custom_fields"] = CustomFields;
        }

        PayloadHelpers.MergeExtra(body, Extra);
        return body;
    }
}

/// <summary>
/// Request payload for updating mutable fields on an existing company via <c>PATCH /companies/{id}</c>.
/// Company domain is immutable on update and is intentionally omitted.
/// </summary>
public sealed class UpdateCompanyRequest
{
    /// <summary>
    /// Gets or sets the company name.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the company industry.
    /// </summary>
    public string? Industry { get; set; }

    /// <summary>
    /// Gets or sets the employee count as a string.
    /// </summary>
    public string? EmployeeCount { get; set; }

    /// <summary>
    /// Gets or sets the company phone number.
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// Gets or sets the company LinkedIn URL.
    /// </summary>
    public string? LinkedInUrl { get; set; }

    /// <summary>
    /// Gets or sets the company location summary.
    /// </summary>
    public string? Location { get; set; }

    /// <summary>
    /// Gets or sets the company city.
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// Gets or sets the company state or region.
    /// </summary>
    public string? State { get; set; }

    /// <summary>
    /// Gets or sets the company country.
    /// </summary>
    public string? Country { get; set; }

    /// <summary>
    /// Gets or sets the company postal or ZIP code.
    /// </summary>
    public string? ZipCode { get; set; }

    /// <summary>
    /// Gets or sets the company timezone.
    /// </summary>
    public string? Timezone { get; set; }

    /// <summary>
    /// Gets or sets any additional mutable top-level JSON fields to include in the request body.
    /// </summary>
    public Dictionary<string, object?>? Extra { get; set; }

    internal Dictionary<string, object?> ToPayload()
    {
        var body = new Dictionary<string, object?>();
        PayloadHelpers.SetIfNonEmpty(body, "name", Name);
        PayloadHelpers.SetIfNonEmpty(body, "industry", Industry);
        PayloadHelpers.SetIfNonEmpty(body, "employee_count", EmployeeCount);
        PayloadHelpers.SetIfNonEmpty(body, "phone", Phone);
        PayloadHelpers.SetIfNonEmpty(body, "linkedin_url", LinkedInUrl);
        PayloadHelpers.SetIfNonEmpty(body, "location", Location);
        PayloadHelpers.SetIfNonEmpty(body, "city", City);
        PayloadHelpers.SetIfNonEmpty(body, "state", State);
        PayloadHelpers.SetIfNonEmpty(body, "country", Country);
        PayloadHelpers.SetIfNonEmpty(body, "zip_code", ZipCode);
        PayloadHelpers.SetIfNonEmpty(body, "timezone", Timezone);
        PayloadHelpers.MergeExtra(body, Extra);
        return body;
    }
}

/// <summary>
/// Request payload for querying companies via <c>POST /companies/query</c>.
/// </summary>
public sealed class QueryCompaniesRequest
{
    /// <summary>
    /// Gets or sets a free-text search query.
    /// </summary>
    public string? Search { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to return only qualified companies. Defaults to <see langword="false"/>.
    /// </summary>
    public bool QualifiedOnly { get; set; }

    /// <summary>
    /// Gets or sets a structured filter object.
    /// </summary>
    public Dictionary<string, object?>? Filter { get; set; }

    /// <summary>
    /// Gets or sets the sort field name.
    /// </summary>
    public string? Sort { get; set; }

    /// <summary>
    /// Gets or sets the sort order (for example, <c>asc</c> or <c>desc</c>).
    /// </summary>
    public string? Order { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of companies to return per page. Defaults to 25.
    /// </summary>
    public int? Limit { get; set; }

    /// <summary>
    /// Gets or sets an optional offset for pagination.
    /// </summary>
    public int? Offset { get; set; }

    /// <summary>
    /// Gets or sets the pagination cursor from a previous <see cref="QueryCompaniesResponse.NextCursor"/>.
    /// </summary>
    public string? Cursor { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to include company memory data.
    /// </summary>
    public bool? IncludeMemory { get; set; }

    /// <summary>
    /// Gets or sets specific column keys to return.
    /// </summary>
    public List<string>? Columns { get; set; }

    /// <summary>
    /// Gets or sets any additional top-level JSON fields to include in the query body.
    /// </summary>
    public Dictionary<string, object?>? Extra { get; set; }
}

/// <summary>
/// Paginated response returned by <see cref="CompaniesResource.QueryAsync"/> (<c>POST /companies/query</c>).
/// </summary>
public sealed class QueryCompaniesResponse
{
    /// <summary>
    /// Gets or sets the companies matching the query.
    /// </summary>
    [JsonPropertyName("companies")]
    public List<Company> Companies { get; set; } = new();

    /// <summary>
    /// Gets or sets the cursor for fetching the next page, if any.
    /// </summary>
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether more results are available.
    /// </summary>
    [JsonPropertyName("has_more")]
    public bool HasMore { get; set; }

    /// <summary>
    /// Gets or sets the total count of matching companies (<c>total_count</c>), when provided.
    /// </summary>
    [JsonPropertyName("total_count")]
    public int? TotalCount { get; set; }

    /// <summary>
    /// Gets or sets the total count of matching companies (<c>total</c>), when provided.
    /// </summary>
    [JsonPropertyName("total")]
    public int? Total { get; set; }

    /// <summary>
    /// Gets or sets additional fields returned by the API.
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}
