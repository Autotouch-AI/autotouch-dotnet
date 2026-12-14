# Autotouch .NET SDK

[![NuGet](https://img.shields.io/nuget/v/Autotouch.svg)](https://www.nuget.org/packages/Autotouch)
[![CI](https://github.com/Autotouch-AI/autotouch-dotnet/actions/workflows/ci.yml/badge.svg)](https://github.com/Autotouch-AI/autotouch-dotnet/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://github.com/Autotouch-AI/autotouch-dotnet/blob/main/LICENSE)

Official .NET SDK for [Autotouch AI](https://www.autotouch.ai).

Autotouch is an outbound harness for B2B sales teams: one tool to find your best leads and run multichannel outreach across email, phone calls, and LinkedIn, with a parallel dialer (up to 6 lines at once) and a unified inbox. AI agents research accounts, find verified work emails and mobile numbers, build lists, and draft sequences. Reps approve every email and message before it goes out.

- **Zero external runtime dependencies** — built on `System.Net.Http.HttpClient` and `System.Text.Json`.
- **Typed requests, responses, and exceptions** — handle authentication and API errors with `AutotouchAuthException` and `AutotouchApiException`.
- **Async & cancellation-ready** — every method accepts a `CancellationToken` and supports injecting a shared `HttpClient`.
- **.NET 8.0** supported with full XML documentation and nullable annotations.

## Installation

Install the `Autotouch` package from NuGet:

```bash
dotnet add package Autotouch
```

## Authentication

Generate a scoped Developer API Key in [Autotouch](https://app.autotouch.ai) (**Settings → Developer API Keys**). See the [REST API Quickstart](https://www.autotouch.ai/docs/api/quickstart) for required scopes such as `leads:read`, `leads:write`, `companies:read`, and `companies:write`.

Set `AUTOTOUCH_API_KEY` in your environment and initialize `AutotouchClient`, or pass your key directly:

```bash
export AUTOTOUCH_API_KEY="your-api-key"
```

```csharp
using Autotouch;

using var client = new AutotouchClient(); // Reads AUTOTOUCH_API_KEY

var auth = await client.Auth.CheckAsync();
Console.WriteLine($"Authenticated as {auth.Email} (scopes: {string.Join(", ", auth.GrantedScopes ?? [])})");
```

You can also pass an explicit API key, custom base URL, or an `HttpClient` managed by `IHttpClientFactory`:

```csharp
using var client = new AutotouchClient(
    apiKey: "your-api-key",
    baseUrl: "https://app.autotouch.ai/api",
    httpClient: sharedHttpClient);
```

When a custom `HttpClient` is supplied, `AutotouchClient.Dispose()` leaves it open for the caller to manage.

## Quickstart

### Leads

```csharp
using Autotouch;

using var client = new AutotouchClient();

// Create a lead
var lead = await client.Leads.CreateAsync(new CreateLeadRequest
{
    Email = "alex@acme.com",
    FirstName = "Alex",
    LastName = "Rivera",
    Title = "VP of Sales",
    CompanyName = "Acme Corp",
    CompanyDomain = "acme.com",
    LeadStatus = "qualified",
});

// Fetch a lead by ID
var fetched = await client.Leads.GetAsync(lead.Id!);

// Update scalar profile fields (PUT /leads/{id})
var updated = await client.Leads.UpdateAsync(lead.Id!, new UpdateLeadRequest
{
    Title = "SVP of Sales",
});

// Merge additional email or phone contact channels (POST /leads/{id}/contact-channels)
await client.Leads.AddContactChannelsAsync(lead.Id!, new ContactChannelsRequest
{
    Emails = ["alex.rivera@acme.com"],
    Phones = ["+14155550199"],
});

// Query leads (emails are returned in EmailAddresses; GetPrimaryEmail() resolves the primary address)
var page = await client.Leads.QueryAsync(new QueryLeadsRequest
{
    Search = "acme.com",
    Limit = 25,
});

foreach (var item in page.Leads)
{
    Console.WriteLine($"{item.Id}: {item.GetPrimaryEmail()}");
}

// Upsert a lead by email (updates scalar profile fields if matched, creates otherwise)
var upserted = await client.Leads.UpsertByEmailAsync("alex@acme.com", new CreateLeadRequest
{
    Title = "CRO",
    CompanyName = "Acme Corp",
});

// Delete one or more leads
await client.Leads.DeleteAsync(lead.Id!);
```

### Companies

```csharp
using Autotouch;

using var client = new AutotouchClient();

// Create a company (employee_count is sent as a string)
var company = await client.Companies.CreateAsync(new CreateCompanyRequest
{
    Name = "Acme Corp",
    Domain = "acme.com",
    Industry = "Software",
    EmployeeCount = "120",
    City = "New York",
    Country = "United States",
});

// Fetch a company by ID
var fetched = await client.Companies.GetAsync(company.Id!);

// Update mutable company fields (PATCH /companies/{id}; domain is immutable)
var updated = await client.Companies.UpdateAsync(company.Id!, new UpdateCompanyRequest
{
    Industry = "B2B SaaS",
});

// Query companies
var page = await client.Companies.QueryAsync(new QueryCompaniesRequest
{
    Search = "acme.com",
    QualifiedOnly = false,
    Limit = 25,
});

foreach (var item in page.Companies)
{
    Console.WriteLine($"{item.Id}: {item.Name} ({item.Domain})");
}

// Delete one or more companies
await client.Companies.DeleteAsync(company.Id!);
```

### Error Handling

Non-2xx responses throw `AutotouchApiException` (and HTTP 401 or a missing API key throws `AutotouchAuthException`, which inherits from `AutotouchApiException`):

```csharp
try
{
    var auth = await client.Auth.CheckAsync();
    Console.WriteLine($"OK: {auth.Email}");
}
catch (AutotouchAuthException ex)
{
    Console.Error.WriteLine($"Authentication failed ({(int)ex.StatusCode}): {ex.Message}");
}
catch (AutotouchApiException ex) when (ex.IsNotFound)
{
    Console.Error.WriteLine($"Resource not found: {ex.Message}");
}
catch (AutotouchApiException ex) when (ex.IsRateLimited)
{
    Console.Error.WriteLine($"Rate limited: {ex.Message}");
}
catch (AutotouchApiException ex)
{
    Console.Error.WriteLine($"API error ({(int)ex.StatusCode}, request {ex.RequestId}): {ex.Message}");
}
```

## API Reference

| Method | HTTP Endpoint | Description |
| --- | --- | --- |
| `client.Auth.CheckAsync()` | `GET /auth/check` | Verify credentials and inspect granted scopes |
| `client.Leads.CreateAsync(req)` | `POST /leads/` | Create a lead |
| `client.Leads.GetAsync(id)` | `GET /leads/{id}` | Retrieve a lead by ID |
| `client.Leads.UpdateAsync(id, req)` | `PUT /leads/{id}` | Update a lead's scalar profile fields |
| `client.Leads.AddContactChannelsAsync(id, req)` | `POST /leads/{id}/contact-channels` | Merge email or phone contact channels onto a lead |
| `client.Leads.QueryAsync(req)` | `POST /leads/query` | Search, filter, and paginate leads |
| `client.Leads.UpsertByEmailAsync(email, req)` | `POST /leads/query` + `PUT`/`POST` | Update matching lead by email or create a new lead |
| `client.Leads.DeleteAsync(ids)` | `POST /leads/delete` | Delete one or more leads by ID |
| `client.Companies.CreateAsync(req)` | `POST /companies/` | Create a company |
| `client.Companies.GetAsync(id)` | `GET /companies/{id}` | Retrieve a company by ID |
| `client.Companies.UpdateAsync(id, req)` | `PATCH /companies/{id}` | Update mutable company fields |
| `client.Companies.QueryAsync(req)` | `POST /companies/query` | Search, filter, and paginate companies |
| `client.Companies.DeleteAsync(ids)` | `POST /companies/delete` | Delete one or more companies by ID |

## Related Resources

- [Autotouch AI](https://www.autotouch.ai)
- [REST API Quickstart](https://www.autotouch.ai/docs/api/quickstart)
- [Integrations](https://www.autotouch.ai/integrations)
- [Autotouch App](https://app.autotouch.ai)

## License

MIT — see [LICENSE](https://github.com/Autotouch-AI/autotouch-dotnet/blob/main/LICENSE).
