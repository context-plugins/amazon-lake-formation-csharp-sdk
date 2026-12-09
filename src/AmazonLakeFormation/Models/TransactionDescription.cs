using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models.Enums;

namespace AmazonLakeFormation.Models;

public record TransactionDescription
{
    /// <summary>
    /// The ID of the transaction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransactionId")]
    public string? TransactionId { get; init; }

    /// <summary>
    /// A status of ACTIVE, COMMITTED, or ABORTED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransactionStatus")]
    public TransactionStatusTransactionDescription? TransactionStatus { get; init; }

    /// <summary>
    /// The time when the transaction started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransactionStartTime")]
    public DateTimeOffset? TransactionStartTime { get; init; }

    /// <summary>
    /// The time when the transaction committed or aborted, if it is not currently active.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransactionEndTime")]
    public DateTimeOffset? TransactionEndTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
