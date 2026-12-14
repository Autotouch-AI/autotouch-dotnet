using System.Net;
using System.Text.Json;
using Xunit;

namespace Autotouch.Tests;

public sealed class AutotouchClientTests
{
    private static (AutotouchClient Client, StubHttpMessageHandler Handler, HttpClient HttpClient) CreateTestClient(
        string apiKey = "at_test_key",
        string? baseUrl = "https://api.example.test/api/")
    {
        var handler = new StubHttpMessageHandler();
        var httpClient = new HttpClient(handler);
        var client = new AutotouchClient(apiKey: apiKey, baseUrl: baseUrl, httpClient: httpClient);
        return (client, handler, httpClient);
    }

    [Fact]
    public void Constructor_ThrowsAuthException_WhenApiKeyMissing()
    {
        var previous = Environment.GetEnvironmentVariable(AutotouchClient.ApiKeyEnvironmentVariable);
        try
        {
            Environment.SetEnvironmentVariable(AutotouchClient.ApiKeyEnvironmentVariable, null);
            var ex = Assert.Throws<AutotouchAuthException>(() => new AutotouchClient());
            Assert.Equal(HttpStatusCode.Unauthorized, ex.StatusCode);
            Assert.True(ex.IsAuthError);
        }
        finally
        {
            Environment.SetEnvironmentVariable(AutotouchClient.ApiKeyEnvironmentVariable, previous);
        }
    }

    [Fact]
    public async Task FromEnvironment_UsesAutotouchApiKeyEnvVar()
    {
        var previous = Environment.GetEnvironmentVariable(AutotouchClient.ApiKeyEnvironmentVariable);
        try
        {
            Environment.SetEnvironmentVariable(AutotouchClient.ApiKeyEnvironmentVariable, "at_env_secret");
            using var handler = new StubHttpMessageHandler();
            using var httpClient = new HttpClient(handler);
            handler.EnqueueJson("""{"ok":true,"email":"rep@acme.com","granted_scopes":["leads:read"]}""");

            using var client = AutotouchClient.FromEnvironment(
                baseUrl: "https://api.example.test/api",
                httpClient: httpClient);

            var auth = await client.Auth.CheckAsync();

            Assert.True(auth.Ok);
            Assert.Equal("rep@acme.com", auth.Email);
            Assert.Single(handler.Requests);
            Assert.Equal("Bearer at_env_secret", handler.Requests[0].Authorization);
        }
        finally
        {
            Environment.SetEnvironmentVariable(AutotouchClient.ApiKeyEnvironmentVariable, previous);
        }
    }

    [Fact]
    public void Dispose_DoesNotDisposeCallerProvidedHttpClient()
    {
        var (client, handler, httpClient) = CreateTestClient();
        using (httpClient)
        {
            client.Dispose();
            Assert.False(handler.IsDisposed);
        }

        Assert.True(handler.IsDisposed);
    }

    [Fact]
    public async Task AuthCheckAsync_SendsHeadersAndParsesResponse()
    {
        var (client, handler, httpClient) = CreateTestClient();
        using var httpDisposable = httpClient;
        using var clientDisposable = client;

        handler.EnqueueJson("""
        {
          "ok": true,
          "auth_type": "api_key",
          "user_id": "usr_123",
          "email": "alex@acme.com",
          "organization_id": "org_456",
          "api_key_id": "key_789",
          "api_key_name": "CRM Sync",
          "granted_scopes": ["leads:read", "leads:write", "companies:read", "companies:write"]
        }
        """);

        var result = await client.Auth.CheckAsync();

        Assert.True(result.Ok);
        Assert.Equal("api_key", result.AuthType);
        Assert.Equal("usr_123", result.UserId);
        Assert.Equal("alex@acme.com", result.Email);
        Assert.Equal("org_456", result.OrganizationId);
        Assert.Equal(4, result.GrantedScopes?.Count);

        var req = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Get, req.Method);
        Assert.Equal("https://api.example.test/api/auth/check", req.Uri.ToString());
        Assert.Equal("Bearer at_test_key", req.Authorization);
        Assert.Contains("application/json", req.Accept);
        Assert.Contains("autotouch-dotnet/0.1.0", req.UserAgent);
    }

    [Fact]
    public async Task UnauthorizedResponse_ThrowsAutotouchAuthException()
    {
        var (client, handler, httpClient) = CreateTestClient();
        using var httpDisposable = httpClient;
        using var clientDisposable = client;

        handler.EnqueueJson(
            """{"detail":"Invalid API key"}""",
            HttpStatusCode.Unauthorized,
            new Dictionary<string, string> { ["x-request-id"] = "req_401" });

        var ex = await Assert.ThrowsAsync<AutotouchAuthException>(() => client.Auth.CheckAsync());
        Assert.Equal(HttpStatusCode.Unauthorized, ex.StatusCode);
        Assert.Equal("req_401", ex.RequestId);
        Assert.Contains("Invalid API key", ex.Message);
        Assert.True(ex.IsAuthError);
        Assert.IsAssignableFrom<AutotouchApiException>(ex);
        Assert.IsAssignableFrom<AutotouchException>(ex);
    }

    [Fact]
    public async Task ValidationErrorResponse_ThrowsAutotouchApiExceptionWithFormattedDetails()
    {
        var (client, handler, httpClient) = CreateTestClient();
        using var httpDisposable = httpClient;
        using var clientDisposable = client;

        handler.EnqueueJson(
            """{"detail":[{"loc":["body","employee_count"],"msg":"Input should be a valid string"}]}""",
            HttpStatusCode.UnprocessableEntity);

        var ex = await Assert.ThrowsAsync<AutotouchApiException>(() =>
            client.Companies.CreateAsync(new CreateCompanyRequest { Name = "Acme" }));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, ex.StatusCode);
        Assert.Contains("body.employee_count: Input should be a valid string", ex.Message);
        Assert.False(ex.IsAuthError);
        Assert.False(ex.IsNotFound);
    }

    [Fact]
    public async Task NotFoundResponse_SetsIsNotFound()
    {
        var (client, handler, httpClient) = CreateTestClient();
        using var httpDisposable = httpClient;
        using var clientDisposable = client;

        handler.EnqueueJson("""{"detail":"Lead not found"}""", HttpStatusCode.NotFound);

        var ex = await Assert.ThrowsAsync<AutotouchApiException>(() => client.Leads.GetAsync("lead_missing"));
        Assert.Equal(HttpStatusCode.NotFound, ex.StatusCode);
        Assert.True(ex.IsNotFound);
    }

    [Fact]
    public async Task LeadsCrudAndContactChannels_WorkEndToEnd()
    {
        var (client, handler, httpClient) = CreateTestClient();
        using var httpDisposable = httpClient;
        using var clientDisposable = client;

        // 1. Create
        handler.EnqueueJson("""
        {
          "id": "lead_1",
          "email": "alex@acme.com",
          "first_name": "Alex",
          "last_name": "Rivera",
          "title": "VP of Sales",
          "company_name": "Acme Corp",
          "company_domain": "acme.com"
        }
        """);

        // 2. Get (tests _id fallback and mixed object/string email_addresses)
        handler.EnqueueJson("""
        {
          "_id": "lead_1",
          "first_name": "Alex",
          "email_addresses": [
            {"address": "secondary@acme.com", "is_primary": false},
            {"address": "alex@acme.com", "is_primary": true, "verified": true}
          ],
          "phone_numbers": ["+14155550199"]
        }
        """);

        // 3. Update (PUT scalar profile fields only)
        handler.EnqueueJson("""
        {
          "id": "lead_1",
          "first_name": "Alex",
          "title": "SVP of Sales"
        }
        """);

        // 4. AddContactChannels
        handler.EnqueueJson("""
        {
          "lead": {
            "id": "lead_1",
            "email_addresses": [
              {"address": "alex@acme.com", "is_primary": true},
              {"address": "alex.rivera@acme.com"}
            ]
          }
        }
        """);

        var created = await client.Leads.CreateAsync(new CreateLeadRequest
        {
            Email = "alex@acme.com",
            FirstName = "Alex",
            LastName = "Rivera",
            Title = "VP of Sales",
            CompanyName = "Acme Corp",
            CompanyDomain = "acme.com",
        });
        Assert.Equal("lead_1", created.Id);

        var fetched = await client.Leads.GetAsync("lead_1");
        Assert.Equal("lead_1", fetched.Id);
        Assert.Equal("alex@acme.com", fetched.GetPrimaryEmail());
        Assert.True(fetched.MatchesEmail("ALEX@ACME.COM"));
        Assert.Equal("+14155550199", fetched.PhoneNumbers?[0].GetValue());

        var updated = await client.Leads.UpdateAsync("lead_1", new UpdateLeadRequest
        {
            Title = "SVP of Sales",
        });
        Assert.Equal("SVP of Sales", updated.Title);

        var channels = await client.Leads.AddContactChannelsAsync("lead_1", new ContactChannelsRequest
        {
            Emails = new List<string> { "alex.rivera@acme.com" },
            Phones = new List<string> { "+14155550199" },
        });
        Assert.Equal(2, channels.Lead?.EmailAddresses?.Count);

        // Verify wire payloads
        Assert.Equal(4, handler.Requests.Count);
        Assert.Equal(HttpMethod.Post, handler.Requests[0].Method);
        Assert.Equal("https://api.example.test/api/leads/", handler.Requests[0].Uri.ToString());

        Assert.Equal(HttpMethod.Get, handler.Requests[1].Method);
        Assert.Equal("https://api.example.test/api/leads/lead_1", handler.Requests[1].Uri.ToString());

        Assert.Equal(HttpMethod.Put, handler.Requests[2].Method);
        Assert.Equal("https://api.example.test/api/leads/lead_1", handler.Requests[2].Uri.ToString());
        using (var updateDoc = JsonDocument.Parse(handler.Requests[2].Body!))
        {
            Assert.Equal("SVP of Sales", updateDoc.RootElement.GetProperty("title").GetString());
            Assert.False(updateDoc.RootElement.TryGetProperty("email", out _));
            Assert.False(updateDoc.RootElement.TryGetProperty("email_addresses", out _));
        }

        Assert.Equal(HttpMethod.Post, handler.Requests[3].Method);
        Assert.Equal("https://api.example.test/api/leads/lead_1/contact-channels", handler.Requests[3].Uri.ToString());
        using (var channelsDoc = JsonDocument.Parse(handler.Requests[3].Body!))
        {
            Assert.Equal("alex.rivera@acme.com", channelsDoc.RootElement.GetProperty("emails")[0].GetString());
            Assert.Equal("+14155550199", channelsDoc.RootElement.GetProperty("phones")[0].GetString());
        }
    }

    [Fact]
    public async Task LeadsAddContactChannels_ThrowsWhenEmpty()
    {
        var (client, _, httpClient) = CreateTestClient();
        using var httpDisposable = httpClient;
        using var clientDisposable = client;

        await Assert.ThrowsAsync<ArgumentException>(() =>
            client.Leads.AddContactChannelsAsync("lead_1", new ContactChannelsRequest()));
    }

    [Fact]
    public async Task LeadsQueryAndUpsertByEmail_UpdatesExistingLeadMatchedInEmailAddresses()
    {
        var (client, handler, httpClient) = CreateTestClient();
        using var httpDisposable = httpClient;
        using var clientDisposable = client;

        handler.EnqueueJson("""
        {
          "leads": [
            {
              "id": "lead_existing",
              "first_name": "Alex",
              "email_addresses": [
                {"address": "alex@acme.com", "is_primary": true}
              ]
            }
          ],
          "has_more": false
        }
        """);

        handler.EnqueueJson("""
        {
          "id": "lead_existing",
          "first_name": "Alex",
          "title": "CRO"
        }
        """);

        var upserted = await client.Leads.UpsertByEmailAsync("ALEX@acme.com", new CreateLeadRequest
        {
            Title = "CRO",
            CompanyName = "Acme Corp",
        });

        Assert.Equal("lead_existing", upserted.Id);
        Assert.Equal("CRO", upserted.Title);
        Assert.Equal(2, handler.Requests.Count);
        Assert.Equal("https://api.example.test/api/leads/query", handler.Requests[0].Uri.ToString());
        Assert.Equal(HttpMethod.Put, handler.Requests[1].Method);
        Assert.Equal("https://api.example.test/api/leads/lead_existing", handler.Requests[1].Uri.ToString());

        using var queryDoc = JsonDocument.Parse(handler.Requests[0].Body!);
        Assert.Equal("ALEX@acme.com", queryDoc.RootElement.GetProperty("search").GetString());
        Assert.Equal(25, queryDoc.RootElement.GetProperty("pagination").GetProperty("limit").GetInt32());
    }

    [Fact]
    public async Task LeadsUpsertByEmail_CreatesNewLeadWhenNoMatchFound()
    {
        var (client, handler, httpClient) = CreateTestClient();
        using var httpDisposable = httpClient;
        using var clientDisposable = client;

        handler.EnqueueJson("""{"leads":[],"has_more":false}""");
        handler.EnqueueJson("""{"id":"lead_new","email":"new@acme.com","title":"Head of Sales"}""");

        var created = await client.Leads.UpsertByEmailAsync("new@acme.com", new CreateLeadRequest
        {
            Title = "Head of Sales",
        });

        Assert.Equal("lead_new", created.Id);
        Assert.Equal(2, handler.Requests.Count);
        Assert.Equal(HttpMethod.Post, handler.Requests[1].Method);
        Assert.Equal("https://api.example.test/api/leads/", handler.Requests[1].Uri.ToString());

        using var createDoc = JsonDocument.Parse(handler.Requests[1].Body!);
        Assert.Equal("new@acme.com", createDoc.RootElement.GetProperty("email").GetString());
        Assert.Equal("Head of Sales", createDoc.RootElement.GetProperty("title").GetString());
    }

    [Fact]
    public async Task LeadsDeleteAsync_SendsCanonicalSelectionPayload()
    {
        var (client, handler, httpClient) = CreateTestClient();
        using var httpDisposable = httpClient;
        using var clientDisposable = client;

        handler.EnqueueJson("""{"success":true,"deleted_count":2}""");

        var result = await client.Leads.DeleteAsync(new[] { "lead_1", "lead_2" });

        Assert.True(result.Success);
        Assert.Equal(2, result.DeletedCount);

        var req = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, req.Method);
        Assert.Equal("https://api.example.test/api/leads/delete", req.Uri.ToString());

        using var doc = JsonDocument.Parse(req.Body!);
        var selection = doc.RootElement.GetProperty("selection");
        Assert.Equal("ids", selection.GetProperty("mode").GetString());
        var ids = selection.GetProperty("ids").EnumerateArray().Select(e => e.GetString()).ToArray();
        Assert.Equal(new[] { "lead_1", "lead_2" }, ids);
    }

    [Fact]
    public async Task CompaniesCrudQueryAndDelete_WorkEndToEnd()
    {
        var (client, handler, httpClient) = CreateTestClient();
        using var httpDisposable = httpClient;
        using var clientDisposable = client;

        // 1. Create
        handler.EnqueueJson("""
        {
          "id": "comp_1",
          "name": "Acme Corp",
          "domain": "acme.com",
          "industry": "Software",
          "employee_count": "120"
        }
        """);

        // 2. Get (tests numeric employee_count flexible parsing + _id fallback)
        handler.EnqueueJson("""
        {
          "_id": "comp_1",
          "name": "Acme Corp",
          "domain": "acme.com",
          "employee_count": 120
        }
        """);

        // 3. Update (PATCH without domain)
        handler.EnqueueJson("""
        {
          "id": "comp_1",
          "name": "Acme Corp",
          "domain": "acme.com",
          "industry": "B2B SaaS"
        }
        """);

        // 4. Query
        handler.EnqueueJson("""
        {
          "companies": [
            {"id": "comp_1", "name": "Acme Corp", "domain": "acme.com"}
          ],
          "has_more": false,
          "total_count": 1
        }
        """);

        // 5. Delete
        handler.EnqueueJson("""{"success":true,"deleted_count":1}""");

        var created = await client.Companies.CreateAsync(new CreateCompanyRequest
        {
            Name = "Acme Corp",
            Domain = "acme.com",
            Industry = "Software",
            EmployeeCount = "120",
        });
        Assert.Equal("comp_1", created.Id);
        Assert.Equal("120", created.EmployeeCount);

        var fetched = await client.Companies.GetAsync("comp_1");
        Assert.Equal("comp_1", fetched.Id);
        Assert.Equal("120", fetched.EmployeeCount);

        var updated = await client.Companies.UpdateAsync("comp_1", new UpdateCompanyRequest
        {
            Industry = "B2B SaaS",
        });
        Assert.Equal("B2B SaaS", updated.Industry);

        var page = await client.Companies.QueryAsync(new QueryCompaniesRequest
        {
            Search = "acme.com",
            QualifiedOnly = false,
            Limit = 10,
        });
        Assert.Single(page.Companies);
        Assert.Equal(1, page.TotalCount);

        var deleted = await client.Companies.DeleteAsync("comp_1");
        Assert.True(deleted.Success);

        // Verify wire payloads
        Assert.Equal(5, handler.Requests.Count);

        // Create payload has employee_count as JSON string
        using (var createDoc = JsonDocument.Parse(handler.Requests[0].Body!))
        {
            Assert.Equal(JsonValueKind.String, createDoc.RootElement.GetProperty("employee_count").ValueKind);
            Assert.Equal("120", createDoc.RootElement.GetProperty("employee_count").GetString());
        }

        // Update uses PATCH and does not include domain
        Assert.Equal(HttpMethod.Patch, handler.Requests[2].Method);
        Assert.Equal("https://api.example.test/api/companies/comp_1", handler.Requests[2].Uri.ToString());
        using (var patchDoc = JsonDocument.Parse(handler.Requests[2].Body!))
        {
            Assert.Equal("B2B SaaS", patchDoc.RootElement.GetProperty("industry").GetString());
            Assert.False(patchDoc.RootElement.TryGetProperty("domain", out _));
        }

        // Delete uses canonical selection payload
        Assert.Equal(HttpMethod.Post, handler.Requests[4].Method);
        Assert.Equal("https://api.example.test/api/companies/delete", handler.Requests[4].Uri.ToString());
        using (var deleteDoc = JsonDocument.Parse(handler.Requests[4].Body!))
        {
            var selection = deleteDoc.RootElement.GetProperty("selection");
            Assert.Equal("ids", selection.GetProperty("mode").GetString());
            var ids = selection.GetProperty("ids").EnumerateArray().Select(e => e.GetString()).ToArray();
            Assert.Equal(new[] { "comp_1" }, ids);
        }
    }
}
