namespace Autotouch;

/// <summary>
/// Provides endpoints for creating, retrieving, updating, querying, upserting,
/// managing contact channels for, and deleting leads (<c>/leads/*</c>).
/// </summary>
public sealed class LeadsResource
{
    private readonly AutotouchClient _client;

    internal LeadsResource(AutotouchClient client)
    {
        _client = client;
    }

    /// <summary>
    /// Creates a new lead via <c>POST /leads/</c>.
    /// </summary>
    /// <param name="request">Lead fields to create.</param>
    /// <param name="cancellationToken">A token to cancel the HTTP request.</param>
    /// <returns>The created <see cref="Lead"/>.</returns>
    public Task<Lead> CreateAsync(CreateLeadRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _client.SendAsync<Lead>(HttpMethod.Post, "/leads/", request.ToPayload(), cancellationToken);
    }

    /// <summary>
    /// Retrieves a single lead by identifier via <c>GET /leads/{id}</c>.
    /// </summary>
    /// <param name="leadId">The lead identifier.</param>
    /// <param name="cancellationToken">A token to cancel the HTTP request.</param>
    /// <returns>The matching <see cref="Lead"/>.</returns>
    public Task<Lead> GetAsync(string leadId, CancellationToken cancellationToken = default)
    {
        var id = PayloadHelpers.RequireNonEmpty(leadId, nameof(leadId));
        var path = $"/leads/{Uri.EscapeDataString(id)}";
        return _client.SendAsync<Lead>(HttpMethod.Get, path, payload: null, cancellationToken);
    }

    /// <summary>
    /// Updates scalar profile fields on an existing lead via <c>PUT /leads/{id}</c>.
    /// To merge email addresses or phone numbers onto an existing lead, use
    /// <see cref="AddContactChannelsAsync"/>.
    /// </summary>
    /// <param name="leadId">The lead identifier.</param>
    /// <param name="request">Scalar profile fields to update.</param>
    /// <param name="cancellationToken">A token to cancel the HTTP request.</param>
    /// <returns>The updated <see cref="Lead"/>.</returns>
    public Task<Lead> UpdateAsync(string leadId, UpdateLeadRequest request, CancellationToken cancellationToken = default)
    {
        var id = PayloadHelpers.RequireNonEmpty(leadId, nameof(leadId));
        ArgumentNullException.ThrowIfNull(request);
        var path = $"/leads/{Uri.EscapeDataString(id)}";
        return _client.SendAsync<Lead>(HttpMethod.Put, path, request.ToPayload(), cancellationToken);
    }

    /// <summary>
    /// Merges one or more email addresses or phone numbers onto an existing lead via
    /// <c>POST /leads/{id}/contact-channels</c>.
    /// </summary>
    /// <param name="leadId">The lead identifier.</param>
    /// <param name="request">The contact channels to add.</param>
    /// <param name="cancellationToken">A token to cancel the HTTP request.</param>
    /// <returns>The contact channels response containing the updated lead.</returns>
    public Task<ContactChannelsResponse> AddContactChannelsAsync(
        string leadId,
        ContactChannelsRequest request,
        CancellationToken cancellationToken = default)
    {
        var id = PayloadHelpers.RequireNonEmpty(leadId, nameof(leadId));
        ArgumentNullException.ThrowIfNull(request);
        var path = $"/leads/{Uri.EscapeDataString(id)}/contact-channels";
        return _client.SendAsync<ContactChannelsResponse>(HttpMethod.Post, path, request.ToPayload(), cancellationToken);
    }

    /// <summary>
    /// Searches, filters, and paginates leads via <c>POST /leads/query</c>.
    /// Emails on returned leads are populated in <see cref="Lead.EmailAddresses"/>
    /// (accessible via <see cref="Lead.GetPrimaryEmail"/>).
    /// </summary>
    /// <param name="request">Optional query, filter, sort, and pagination parameters.</param>
    /// <param name="cancellationToken">A token to cancel the HTTP request.</param>
    /// <returns>A paginated <see cref="QueryLeadsResponse"/>.</returns>
    public Task<QueryLeadsResponse> QueryAsync(QueryLeadsRequest? request = null, CancellationToken cancellationToken = default)
    {
        request ??= new QueryLeadsRequest();
        var limit = request.Limit ?? 25;
        if (limit < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(request), "Limit must be at least 1.");
        }

        var pagination = new Dictionary<string, object?> { ["limit"] = limit };
        if (!string.IsNullOrWhiteSpace(request.Cursor))
        {
            pagination["cursor"] = request.Cursor.Trim();
        }

        var body = new Dictionary<string, object?> { ["pagination"] = pagination };
        PayloadHelpers.SetIfNonEmpty(body, "search", request.Search);
        if (request.Filter is not null)
        {
            body["filter"] = request.Filter;
        }

        if (request.Sort is { Count: > 0 })
        {
            body["sort"] = request.Sort;
        }

        if (request.IncludeCount.HasValue)
        {
            body["include_count"] = request.IncludeCount.Value;
        }

        if (request.IncludeResearchData.HasValue)
        {
            body["include_research_data"] = request.IncludeResearchData.Value;
        }

        if (request.VisibleColumns is { Count: > 0 })
        {
            body["visible_columns"] = request.VisibleColumns;
        }

        PayloadHelpers.MergeExtra(body, request.Extra);
        return _client.SendAsync<QueryLeadsResponse>(HttpMethod.Post, "/leads/query", body, cancellationToken);
    }

    /// <summary>
    /// Finds a lead by exact, case-insensitive email match (checking both <see cref="Lead.Email"/>
    /// and <see cref="Lead.EmailAddresses"/>) and updates its scalar profile fields via
    /// <c>PUT /leads/{id}</c>, or creates a new lead via <c>POST /leads/</c> if none matches.
    /// </summary>
    /// <param name="email">The email address used to match or create the lead.</param>
    /// <param name="request">Optional lead profile fields to apply on update or creation.</param>
    /// <param name="cancellationToken">A token to cancel the HTTP request.</param>
    /// <returns>The matched/updated or newly created <see cref="Lead"/>.</returns>
    public async Task<Lead> UpsertByEmailAsync(
        string email,
        CreateLeadRequest? request = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = PayloadHelpers.RequireNonEmpty(email, nameof(email));

        var page = await QueryAsync(
            new QueryLeadsRequest
            {
                Search = normalizedEmail,
                Limit = 25,
            },
            cancellationToken).ConfigureAwait(false);

        foreach (var candidate in page.Leads)
        {
            if (candidate.MatchesEmail(normalizedEmail) && !string.IsNullOrWhiteSpace(candidate.Id))
            {
                if (request is null)
                {
                    return candidate;
                }

                var updateRequest = new UpdateLeadRequest
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Title = request.Title,
                    CompanyName = request.CompanyName,
                    CompanyDomain = request.CompanyDomain,
                    LinkedInUrl = request.LinkedInUrl,
                    City = request.City,
                    State = request.State,
                    Country = request.Country,
                    Location = request.Location,
                    LeadStatus = request.LeadStatus,
                    Notes = request.Notes,
                    Extra = request.Extra,
                };

                if (updateRequest.ToPayload().Count == 0)
                {
                    return candidate;
                }

                return await UpdateAsync(candidate.Id, updateRequest, cancellationToken).ConfigureAwait(false);
            }
        }

        var createRequest = new CreateLeadRequest
        {
            Email = normalizedEmail,
            FirstName = request?.FirstName,
            LastName = request?.LastName,
            Title = request?.Title,
            CompanyName = request?.CompanyName,
            CompanyDomain = request?.CompanyDomain,
            LinkedInUrl = request?.LinkedInUrl,
            PhoneNumber = request?.PhoneNumber,
            PrimaryPhone = request?.PrimaryPhone,
            EmailAddresses = request?.EmailAddresses,
            PhoneNumbers = request?.PhoneNumbers,
            City = request?.City,
            State = request?.State,
            Country = request?.Country,
            Location = request?.Location,
            LeadStatus = request?.LeadStatus,
            Notes = request?.Notes,
            CustomFields = request?.CustomFields,
            Extra = request?.Extra,
        };

        return await CreateAsync(createRequest, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a single lead by identifier via <c>POST /leads/delete</c>.
    /// </summary>
    /// <param name="leadId">The lead identifier to delete.</param>
    /// <param name="cancellationToken">A token to cancel the HTTP request.</param>
    /// <returns>The delete operation response.</returns>
    public Task<DeleteResponse> DeleteAsync(string leadId, CancellationToken cancellationToken = default) =>
        DeleteAsync(new[] { PayloadHelpers.RequireNonEmpty(leadId, nameof(leadId)) }, cancellationToken);

    /// <summary>
    /// Deletes one or more leads by identifier via <c>POST /leads/delete</c>.
    /// </summary>
    /// <param name="leadIds">The lead identifiers to delete.</param>
    /// <param name="cancellationToken">A token to cancel the HTTP request.</param>
    /// <returns>The delete operation response.</returns>
    public Task<DeleteResponse> DeleteAsync(IEnumerable<string> leadIds, CancellationToken cancellationToken = default)
    {
        var ids = PayloadHelpers.NormalizeIds(leadIds, nameof(leadIds));
        var body = new Dictionary<string, object?>
        {
            ["selection"] = new Dictionary<string, object?>
            {
                ["mode"] = "ids",
                ["ids"] = ids,
            },
        };

        return _client.SendAsync<DeleteResponse>(HttpMethod.Post, "/leads/delete", body, cancellationToken);
    }
}
