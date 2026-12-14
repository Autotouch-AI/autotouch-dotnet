namespace Autotouch;

/// <summary>
/// Provides endpoints for creating, retrieving, updating, querying,
/// and deleting companies (<c>/companies/*</c>).
/// </summary>
public sealed class CompaniesResource
{
    private readonly AutotouchClient _client;

    internal CompaniesResource(AutotouchClient client)
    {
        _client = client;
    }

    /// <summary>
    /// Creates a new company via <c>POST /companies/</c>.
    /// </summary>
    /// <param name="request">Company fields to create.</param>
    /// <param name="cancellationToken">A token to cancel the HTTP request.</param>
    /// <returns>The created <see cref="Company"/>.</returns>
    public Task<Company> CreateAsync(CreateCompanyRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _client.SendAsync<Company>(HttpMethod.Post, "/companies/", request.ToPayload(), cancellationToken);
    }

    /// <summary>
    /// Retrieves a single company by identifier via <c>GET /companies/{id}</c>.
    /// </summary>
    /// <param name="companyId">The company identifier.</param>
    /// <param name="cancellationToken">A token to cancel the HTTP request.</param>
    /// <returns>The matching <see cref="Company"/>.</returns>
    public Task<Company> GetAsync(string companyId, CancellationToken cancellationToken = default)
    {
        var id = PayloadHelpers.RequireNonEmpty(companyId, nameof(companyId));
        var path = $"/companies/{Uri.EscapeDataString(id)}";
        return _client.SendAsync<Company>(HttpMethod.Get, path, payload: null, cancellationToken);
    }

    /// <summary>
    /// Updates mutable fields on an existing company via <c>PATCH /companies/{id}</c>.
    /// Company domain is immutable on update and is not accepted by this endpoint.
    /// </summary>
    /// <param name="companyId">The company identifier.</param>
    /// <param name="request">Mutable company fields to update.</param>
    /// <param name="cancellationToken">A token to cancel the HTTP request.</param>
    /// <returns>The updated <see cref="Company"/>.</returns>
    public Task<Company> UpdateAsync(string companyId, UpdateCompanyRequest request, CancellationToken cancellationToken = default)
    {
        var id = PayloadHelpers.RequireNonEmpty(companyId, nameof(companyId));
        ArgumentNullException.ThrowIfNull(request);
        var path = $"/companies/{Uri.EscapeDataString(id)}";
        return _client.SendAsync<Company>(HttpMethod.Patch, path, request.ToPayload(), cancellationToken);
    }

    /// <summary>
    /// Searches, filters, and paginates companies via <c>POST /companies/query</c>.
    /// </summary>
    /// <param name="request">Optional query, filter, sort, and pagination parameters.</param>
    /// <param name="cancellationToken">A token to cancel the HTTP request.</param>
    /// <returns>A paginated <see cref="QueryCompaniesResponse"/>.</returns>
    public Task<QueryCompaniesResponse> QueryAsync(QueryCompaniesRequest? request = null, CancellationToken cancellationToken = default)
    {
        request ??= new QueryCompaniesRequest();
        var limit = request.Limit ?? 25;
        if (limit < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(request), "Limit must be at least 1.");
        }

        var body = new Dictionary<string, object?>
        {
            ["qualified_only"] = request.QualifiedOnly,
            ["limit"] = limit,
        };

        PayloadHelpers.SetIfNonEmpty(body, "search", request.Search);
        if (request.Filter is not null)
        {
            body["filter"] = request.Filter;
        }

        PayloadHelpers.SetIfNonEmpty(body, "sort", request.Sort);
        PayloadHelpers.SetIfNonEmpty(body, "order", request.Order);
        if (request.Offset.HasValue)
        {
            body["offset"] = request.Offset.Value;
        }

        if (!string.IsNullOrWhiteSpace(request.Cursor))
        {
            body["cursor"] = request.Cursor.Trim();
        }

        if (request.IncludeMemory.HasValue)
        {
            body["include_memory"] = request.IncludeMemory.Value;
        }

        if (request.Columns is { Count: > 0 })
        {
            body["columns"] = request.Columns;
        }

        PayloadHelpers.MergeExtra(body, request.Extra);
        return _client.SendAsync<QueryCompaniesResponse>(HttpMethod.Post, "/companies/query", body, cancellationToken);
    }

    /// <summary>
    /// Deletes a single company by identifier via <c>POST /companies/delete</c>.
    /// </summary>
    /// <param name="companyId">The company identifier to delete.</param>
    /// <param name="cancellationToken">A token to cancel the HTTP request.</param>
    /// <returns>The delete operation response.</returns>
    public Task<DeleteResponse> DeleteAsync(string companyId, CancellationToken cancellationToken = default) =>
        DeleteAsync(new[] { PayloadHelpers.RequireNonEmpty(companyId, nameof(companyId)) }, cancellationToken);

    /// <summary>
    /// Deletes one or more companies by identifier via <c>POST /companies/delete</c>.
    /// </summary>
    /// <param name="companyIds">The company identifiers to delete.</param>
    /// <param name="cancellationToken">A token to cancel the HTTP request.</param>
    /// <returns>The delete operation response.</returns>
    public Task<DeleteResponse> DeleteAsync(IEnumerable<string> companyIds, CancellationToken cancellationToken = default)
    {
        var ids = PayloadHelpers.NormalizeIds(companyIds, nameof(companyIds));
        var body = new Dictionary<string, object?>
        {
            ["selection"] = new Dictionary<string, object?>
            {
                ["mode"] = "ids",
                ["ids"] = ids,
            },
        };

        return _client.SendAsync<DeleteResponse>(HttpMethod.Post, "/companies/delete", body, cancellationToken);
    }
}
