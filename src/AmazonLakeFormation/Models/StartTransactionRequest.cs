using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models.Enums;

namespace AmazonLakeFormation.Models;

public record StartTransactionRequest
{
    /// <summary>
    /// Indicates whether this transaction should be read only or read and write. Writes made using a read-only transaction ID will be rejected. Read-only transactions do not need to be committed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransactionType")]
    public TransactionType? TransactionType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
