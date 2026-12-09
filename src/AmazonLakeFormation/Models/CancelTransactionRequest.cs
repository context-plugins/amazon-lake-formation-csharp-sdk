using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record CancelTransactionRequest
{
    /// <summary>
    /// The transaction to cancel.
    /// </summary>
    [JsonPropertyName("TransactionId")]
    public required string TransactionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
