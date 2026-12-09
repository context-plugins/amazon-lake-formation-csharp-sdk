using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record DescribeTransactionRequest
{
    /// <summary>
    /// The transaction for which to return status.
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
