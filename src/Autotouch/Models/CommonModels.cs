using System.Text.Json;
using System.Text.Json.Serialization;

namespace Autotouch;

/// <summary>
/// Specifies a sort field and direction for query requests.
/// </summary>
public sealed class SortSpec
{
    /// <summary>
    /// Gets or sets the field name to sort by.
    /// </summary>
    [JsonPropertyName("field")]
    public string Field { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the sort direction (for example, <c>asc</c> or <c>desc</c>).
    /// </summary>
    [JsonPropertyName("order")]
    public string? Order { get; set; }
}

/// <summary>
/// Response returned by <see cref="LeadsResource.DeleteAsync(IEnumerable{string}, CancellationToken)"/>
/// and <see cref="CompaniesResource.DeleteAsync(IEnumerable{string}, CancellationToken)"/>.
/// </summary>
public sealed class DeleteResponse
{
    /// <summary>
    /// Gets or sets a value indicating whether the delete operation succeeded.
    /// </summary>
    [JsonPropertyName("success")]
    public bool? Success { get; set; }

    /// <summary>
    /// Gets or sets the operation status string.
    /// </summary>
    [JsonPropertyName("status")]
    public string? Status { get; set; }

    /// <summary>
    /// Gets or sets the asynchronous job identifier, if deletion was queued.
    /// </summary>
    [JsonPropertyName("job_id")]
    public string? JobId { get; set; }

    /// <summary>
    /// Gets or sets the background task identifier, if applicable.
    /// </summary>
    [JsonPropertyName("task_id")]
    public string? TaskId { get; set; }

    /// <summary>
    /// Gets or sets the durable operation run identifier, if applicable.
    /// </summary>
    [JsonPropertyName("operation_run_id")]
    public string? OperationRunId { get; set; }

    /// <summary>
    /// Gets or sets the number of records matched by the selection.
    /// </summary>
    [JsonPropertyName("matched_count")]
    public int? MatchedCount { get; set; }

    /// <summary>
    /// Gets or sets the number of records queued for deletion.
    /// </summary>
    [JsonPropertyName("queued_count")]
    public int? QueuedCount { get; set; }

    /// <summary>
    /// Gets or sets the number of records deleted synchronously.
    /// </summary>
    [JsonPropertyName("deleted_count")]
    public int? DeletedCount { get; set; }

    /// <summary>
    /// Gets or sets an optional status message returned by the API.
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }

    /// <summary>
    /// Gets or sets additional fields returned by the API.
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }
}
