using System.Text.Json;
using System.Text.Json.Serialization;

namespace Autotouch;

/// <summary>
/// Represents an email entry attached to a <see cref="Lead"/>.
/// </summary>
[JsonConverter(typeof(EmailAddressConverter))]
public sealed class EmailAddress
{
    /// <summary>
    /// Gets or sets the email address string (<c>address</c> field).
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Gets or sets an alternate email field (<c>email</c>) if returned by the API.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Gets or sets the email channel type (for example, <c>work</c>).
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// Gets or sets the verification or deliverability status.
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this email is marked primary (<c>is_primary</c>).
    /// </summary>
    public bool? IsPrimary { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this email is marked primary (<c>primary</c>).
    /// </summary>
    public bool? Primary { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this email address is verified.
    /// </summary>
    public bool? Verified { get; set; }

    /// <summary>
    /// Returns the trimmed email string from <see cref="Address"/> or <see cref="Email"/>.
    /// </summary>
    /// <returns>The resolved email address, or <see langword="null"/> if neither field is set.</returns>
    public string? GetValue()
    {
        if (!string.IsNullOrWhiteSpace(Address))
        {
            return Address.Trim();
        }

        if (!string.IsNullOrWhiteSpace(Email))
        {
            return Email.Trim();
        }

        return null;
    }
}

/// <summary>
/// Represents a phone number entry attached to a <see cref="Lead"/>.
/// </summary>
[JsonConverter(typeof(PhoneNumberConverter))]
public sealed class PhoneNumber
{
    /// <summary>
    /// Gets or sets the phone number string (<c>number</c> field).
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// Gets or sets an alternate phone field (<c>phone</c>) if returned by the API.
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// Gets or sets the phone number type (for example, <c>mobile</c> or <c>direct</c>).
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// Gets or sets the verification status of the phone number.
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this phone number is primary (<c>is_primary</c>).
    /// </summary>
    public bool? IsPrimary { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this phone number is primary (<c>primary</c>).
    /// </summary>
    public bool? Primary { get; set; }

    /// <summary>
    /// Returns the trimmed phone number from <see cref="Number"/> or <see cref="Phone"/>.
    /// </summary>
    /// <returns>The resolved phone number, or <see langword="null"/> if neither field is set.</returns>
    public string? GetValue()
    {
        if (!string.IsNullOrWhiteSpace(Number))
        {
            return Number.Trim();
        }

        if (!string.IsNullOrWhiteSpace(Phone))
        {
            return Phone.Trim();
        }

        return null;
    }
}

/// <summary>
/// Represents a lead record returned by the Autotouch API.
/// </summary>
public sealed class Lead : IJsonOnDeserialized
{
    /// <summary>
    /// Gets or sets the lead identifier.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// Gets or sets the lead's top-level email address, when present.
    /// </summary>
    [JsonPropertyName("email")]
    public string? Email { get; set; }

    /// <summary>
    /// Gets or sets the lead's first name.
    /// </summary>
    [JsonPropertyName("first_name")]
    public string? FirstName { get; set; }

    /// <summary>
    /// Gets or sets the lead's last name.
    /// </summary>
    [JsonPropertyName("last_name")]
    public string? LastName { get; set; }

    /// <summary>
    /// Gets or sets the lead's full name.
    /// </summary>
    [JsonPropertyName("full_name")]
    public string? FullName { get; set; }

    /// <summary>
    /// Gets or sets the lead's job title.
    /// </summary>
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    /// <summary>
    /// Gets or sets the lead's company name.
    /// </summary>
    [JsonPropertyName("company_name")]
    public string? CompanyName { get; set; }

    /// <summary>
    /// Gets or sets the lead's company domain.
    /// </summary>
    [JsonPropertyName("company_domain")]
    public string? CompanyDomain { get; set; }

    /// <summary>
    /// Gets or sets the linked company identifier.
    /// </summary>
    [JsonPropertyName("company_id")]
    public string? CompanyId { get; set; }

    /// <summary>
    /// Gets or sets the lead's LinkedIn profile URL.
    /// </summary>
    [JsonPropertyName("linkedin_url")]
    public string? LinkedInUrl { get; set; }

    /// <summary>
    /// Gets or sets the lead's top-level phone number, when present.
    /// </summary>
    [JsonPropertyName("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Gets or sets the lead's primary phone number, when present.
    /// </summary>
    [JsonPropertyName("primary_phone")]
    public string? PrimaryPhone { get; set; }

    /// <summary>
    /// Gets or sets the list of email addresses attached to the lead.
    /// </summary>
    [JsonPropertyName("email_addresses")]
    public List<EmailAddress>? EmailAddresses { get; set; }

    /// <summary>
    /// Gets or sets the list of phone numbers attached to the lead.
    /// </summary>
    [JsonPropertyName("phone_numbers")]
    public List<PhoneNumber>? PhoneNumbers { get; set; }

    /// <summary>
    /// Gets or sets the lead's city.
    /// </summary>
    [JsonPropertyName("city")]
    public string? City { get; set; }

    /// <summary>
    /// Gets or sets the lead's state or region.
    /// </summary>
    [JsonPropertyName("state")]
    public string? State { get; set; }

    /// <summary>
    /// Gets or sets the lead's country.
    /// </summary>
    [JsonPropertyName("country")]
    public string? Country { get; set; }

    /// <summary>
    /// Gets or sets the lead's location summary string.
    /// </summary>
    [JsonPropertyName("location")]
    public string? Location { get; set; }

    /// <summary>
    /// Gets or sets the lead status.
    /// </summary>
    [JsonPropertyName("lead_status")]
    public string? LeadStatus { get; set; }

    /// <summary>
    /// Gets or sets free-form notes for the lead.
    /// </summary>
    [JsonPropertyName("notes")]
    public string? Notes { get; set; }

    /// <summary>
    /// Gets or sets workspace custom fields attached to the lead.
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

    /// <summary>
    /// Returns the lead's primary email address, checking <see cref="Email"/> first and then
    /// <see cref="EmailAddresses"/> (preferring entries marked primary).
    /// </summary>
    /// <returns>The primary email address, or <see langword="null"/> if none is present.</returns>
    public string? GetPrimaryEmail()
    {
        if (!string.IsNullOrWhiteSpace(Email))
        {
            return Email.Trim();
        }

        if (EmailAddresses is null || EmailAddresses.Count == 0)
        {
            return null;
        }

        string? first = null;
        foreach (var entry in EmailAddresses)
        {
            var value = entry.GetValue();
            if (string.IsNullOrEmpty(value))
            {
                continue;
            }

            if (entry.IsPrimary == true || entry.Primary == true)
            {
                return value;
            }

            first ??= value;
        }

        return first;
    }

    /// <summary>
    /// Reports whether the lead has an email matching <paramref name="email"/> (case-insensitive)
    /// in <see cref="Email"/> or <see cref="EmailAddresses"/>.
    /// </summary>
    /// <param name="email">The email address to match.</param>
    /// <returns><see langword="true"/> if matched; otherwise <see langword="false"/>.</returns>
    public bool MatchesEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        var target = email.Trim();
        if (!string.IsNullOrWhiteSpace(Email)
            && string.Equals(Email.Trim(), target, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (EmailAddresses is not null)
        {
            foreach (var entry in EmailAddresses)
            {
                var value = entry.GetValue();
                if (!string.IsNullOrEmpty(value)
                    && string.Equals(value, target, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
        }

        return false;
    }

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
/// Request payload for creating a lead via <c>POST /leads/</c>.
/// </summary>
public sealed class CreateLeadRequest
{
    /// <summary>
    /// Gets or sets the lead's email address.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Gets or sets the lead's first name.
    /// </summary>
    public string? FirstName { get; set; }

    /// <summary>
    /// Gets or sets the lead's last name.
    /// </summary>
    public string? LastName { get; set; }

    /// <summary>
    /// Gets or sets the lead's job title.
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Gets or sets the lead's company name.
    /// </summary>
    public string? CompanyName { get; set; }

    /// <summary>
    /// Gets or sets the lead's company domain.
    /// </summary>
    public string? CompanyDomain { get; set; }

    /// <summary>
    /// Gets or sets the lead's LinkedIn profile URL.
    /// </summary>
    public string? LinkedInUrl { get; set; }

    /// <summary>
    /// Gets or sets the lead's phone number.
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Gets or sets the lead's primary phone number.
    /// </summary>
    public string? PrimaryPhone { get; set; }

    /// <summary>
    /// Gets or sets structured email addresses to attach on creation.
    /// </summary>
    public List<EmailAddress>? EmailAddresses { get; set; }

    /// <summary>
    /// Gets or sets structured phone numbers to attach on creation.
    /// </summary>
    public List<PhoneNumber>? PhoneNumbers { get; set; }

    /// <summary>
    /// Gets or sets the lead's city.
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// Gets or sets the lead's state or region.
    /// </summary>
    public string? State { get; set; }

    /// <summary>
    /// Gets or sets the lead's country.
    /// </summary>
    public string? Country { get; set; }

    /// <summary>
    /// Gets or sets the lead's location summary string.
    /// </summary>
    public string? Location { get; set; }

    /// <summary>
    /// Gets or sets the lead status.
    /// </summary>
    public string? LeadStatus { get; set; }

    /// <summary>
    /// Gets or sets notes for the lead.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Gets or sets custom fields to set on the lead.
    /// </summary>
    public Dictionary<string, object?>? CustomFields { get; set; }

    /// <summary>
    /// Gets or sets any additional top-level JSON fields to include in the request body.
    /// </summary>
    public Dictionary<string, object?>? Extra { get; set; }

    internal Dictionary<string, object?> ToPayload()
    {
        var body = new Dictionary<string, object?>();
        PayloadHelpers.SetIfNonEmpty(body, "email", Email);
        PayloadHelpers.SetIfNonEmpty(body, "first_name", FirstName);
        PayloadHelpers.SetIfNonEmpty(body, "last_name", LastName);
        PayloadHelpers.SetIfNonEmpty(body, "title", Title);
        PayloadHelpers.SetIfNonEmpty(body, "company_name", CompanyName);
        PayloadHelpers.SetIfNonEmpty(body, "company_domain", CompanyDomain);
        PayloadHelpers.SetIfNonEmpty(body, "linkedin_url", LinkedInUrl);
        PayloadHelpers.SetIfNonEmpty(body, "phone_number", PhoneNumber);
        PayloadHelpers.SetIfNonEmpty(body, "primary_phone", PrimaryPhone);
        if (EmailAddresses is { Count: > 0 })
        {
            body["email_addresses"] = EmailAddresses;
        }

        if (PhoneNumbers is { Count: > 0 })
        {
            body["phone_numbers"] = PhoneNumbers;
        }

        PayloadHelpers.SetIfNonEmpty(body, "city", City);
        PayloadHelpers.SetIfNonEmpty(body, "state", State);
        PayloadHelpers.SetIfNonEmpty(body, "country", Country);
        PayloadHelpers.SetIfNonEmpty(body, "location", Location);
        PayloadHelpers.SetIfNonEmpty(body, "lead_status", LeadStatus);
        PayloadHelpers.SetIfNonEmpty(body, "notes", Notes);
        if (CustomFields is not null)
        {
            body["custom_fields"] = CustomFields;
        }

        PayloadHelpers.MergeExtra(body, Extra);
        return body;
    }
}

/// <summary>
/// Request payload for updating scalar profile fields on an existing lead via <c>PUT /leads/{id}</c>.
/// To add email addresses or phone numbers to an existing lead, use
/// <see cref="LeadsResource.AddContactChannelsAsync"/>.
/// </summary>
public sealed class UpdateLeadRequest
{
    /// <summary>
    /// Gets or sets the lead's first name.
    /// </summary>
    public string? FirstName { get; set; }

    /// <summary>
    /// Gets or sets the lead's last name.
    /// </summary>
    public string? LastName { get; set; }

    /// <summary>
    /// Gets or sets the lead's job title.
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Gets or sets the lead's company name.
    /// </summary>
    public string? CompanyName { get; set; }

    /// <summary>
    /// Gets or sets the lead's company domain.
    /// </summary>
    public string? CompanyDomain { get; set; }

    /// <summary>
    /// Gets or sets the lead's LinkedIn profile URL.
    /// </summary>
    public string? LinkedInUrl { get; set; }

    /// <summary>
    /// Gets or sets the lead's city.
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// Gets or sets the lead's state or region.
    /// </summary>
    public string? State { get; set; }

    /// <summary>
    /// Gets or sets the lead's country.
    /// </summary>
    public string? Country { get; set; }

    /// <summary>
    /// Gets or sets the lead's location summary string.
    /// </summary>
    public string? Location { get; set; }

    /// <summary>
    /// Gets or sets the lead status.
    /// </summary>
    public string? LeadStatus { get; set; }

    /// <summary>
    /// Gets or sets notes for the lead.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Gets or sets any additional scalar top-level JSON fields to include in the request body.
    /// </summary>
    public Dictionary<string, object?>? Extra { get; set; }

    internal Dictionary<string, object?> ToPayload()
    {
        var body = new Dictionary<string, object?>();
        PayloadHelpers.SetIfNonEmpty(body, "first_name", FirstName);
        PayloadHelpers.SetIfNonEmpty(body, "last_name", LastName);
        PayloadHelpers.SetIfNonEmpty(body, "title", Title);
        PayloadHelpers.SetIfNonEmpty(body, "company_name", CompanyName);
        PayloadHelpers.SetIfNonEmpty(body, "company_domain", CompanyDomain);
        PayloadHelpers.SetIfNonEmpty(body, "linkedin_url", LinkedInUrl);
        PayloadHelpers.SetIfNonEmpty(body, "city", City);
        PayloadHelpers.SetIfNonEmpty(body, "state", State);
        PayloadHelpers.SetIfNonEmpty(body, "country", Country);
        PayloadHelpers.SetIfNonEmpty(body, "location", Location);
        PayloadHelpers.SetIfNonEmpty(body, "lead_status", LeadStatus);
        PayloadHelpers.SetIfNonEmpty(body, "notes", Notes);
        PayloadHelpers.MergeExtra(body, Extra);
        return body;
    }
}

/// <summary>
/// Request payload for merging email addresses and/or phone numbers onto an existing lead
/// via <c>POST /leads/{id}/contact-channels</c>.
/// </summary>
public sealed class ContactChannelsRequest
{
    /// <summary>
    /// Gets or sets plain email strings to merge onto the lead.
    /// </summary>
    public List<string>? Emails { get; set; }

    /// <summary>
    /// Gets or sets plain phone number strings to merge onto the lead.
    /// </summary>
    public List<string>? Phones { get; set; }

    /// <summary>
    /// Gets or sets structured email entries to merge onto the lead instead of <see cref="Emails"/>.
    /// </summary>
    public List<EmailAddress>? EmailEntries { get; set; }

    /// <summary>
    /// Gets or sets structured phone entries to merge onto the lead instead of <see cref="Phones"/>.
    /// </summary>
    public List<PhoneNumber>? PhoneEntries { get; set; }

    internal Dictionary<string, object?> ToPayload()
    {
        if (Emails is { Count: > 0 } && EmailEntries is { Count: > 0 })
        {
            throw new ArgumentException("Specify either Emails or EmailEntries, not both.");
        }

        if (Phones is { Count: > 0 } && PhoneEntries is { Count: > 0 })
        {
            throw new ArgumentException("Specify either Phones or PhoneEntries, not both.");
        }

        var body = new Dictionary<string, object?>();
        if (Emails is { Count: > 0 })
        {
            body["emails"] = Emails;
        }
        else if (EmailEntries is { Count: > 0 })
        {
            body["emails"] = EmailEntries;
        }

        if (Phones is { Count: > 0 })
        {
            body["phones"] = Phones;
        }
        else if (PhoneEntries is { Count: > 0 })
        {
            body["phones"] = PhoneEntries;
        }

        if (body.Count == 0)
        {
            throw new ArgumentException("Provide at least one email or phone contact channel.");
        }

        return body;
    }
}

/// <summary>
/// Response returned by <see cref="LeadsResource.AddContactChannelsAsync"/>.
/// </summary>
public sealed class ContactChannelsResponse
{
    /// <summary>
    /// Gets or sets the updated lead record, when returned by the API.
    /// </summary>
    [JsonPropertyName("lead")]
    public Lead? Lead { get; set; }

    /// <summary>
    /// Gets or sets additional fields returned by the API.
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}

/// <summary>
/// Request payload for querying leads via <c>POST /leads/query</c>.
/// </summary>
public sealed class QueryLeadsRequest
{
    /// <summary>
    /// Gets or sets a free-text search query (matches names, emails, companies, etc.).
    /// </summary>
    public string? Search { get; set; }

    /// <summary>
    /// Gets or sets a structured filter object.
    /// </summary>
    public Dictionary<string, object?>? Filter { get; set; }

    /// <summary>
    /// Gets or sets sort specifications.
    /// </summary>
    public List<SortSpec>? Sort { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of leads to return per page. Defaults to 25.
    /// </summary>
    public int? Limit { get; set; }

    /// <summary>
    /// Gets or sets the pagination cursor from a previous <see cref="QueryLeadsResponse.NextCursor"/>.
    /// </summary>
    public string? Cursor { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to include the total matching lead count.
    /// </summary>
    public bool? IncludeCount { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to include research column data.
    /// </summary>
    public bool? IncludeResearchData { get; set; }

    /// <summary>
    /// Gets or sets specific visible column keys to return.
    /// </summary>
    public List<string>? VisibleColumns { get; set; }

    /// <summary>
    /// Gets or sets any additional top-level JSON fields to include in the query body.
    /// </summary>
    public Dictionary<string, object?>? Extra { get; set; }
}

/// <summary>
/// Paginated response returned by <see cref="LeadsResource.QueryAsync"/> (<c>POST /leads/query</c>).
/// </summary>
public sealed class QueryLeadsResponse
{
    /// <summary>
    /// Gets or sets the leads matching the query.
    /// </summary>
    [JsonPropertyName("leads")]
    public List<Lead> Leads { get; set; } = new();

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
    /// Gets or sets the total count of matching leads, when requested.
    /// </summary>
    [JsonPropertyName("total_count")]
    public int? TotalCount { get; set; }

    /// <summary>
    /// Gets or sets additional fields returned by the API.
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}

internal static class PayloadHelpers
{
    public static void SetIfNonEmpty(Dictionary<string, object?> destination, string key, string? value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            destination[key] = value;
        }
    }

    public static void MergeExtra(Dictionary<string, object?> destination, Dictionary<string, object?>? extra)
    {
        if (extra is null)
        {
            return;
        }

        foreach (var pair in extra)
        {
            if (pair.Value is not null)
            {
                destination[pair.Key] = pair.Value;
            }
        }
    }

    public static string RequireNonEmpty(string? value, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{paramName} must not be null or whitespace.", paramName);
        }

        return value.Trim();
    }

    public static List<string> NormalizeIds(IEnumerable<string>? ids, string paramName)
    {
        ArgumentNullException.ThrowIfNull(ids, paramName);

        var normalized = new List<string>();
        foreach (var id in ids)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException($"{paramName} must not contain null or whitespace entries.", paramName);
            }

            normalized.Add(id.Trim());
        }

        if (normalized.Count == 0)
        {
            throw new ArgumentException($"{paramName} must contain at least one ID.", paramName);
        }

        return normalized;
    }
}
