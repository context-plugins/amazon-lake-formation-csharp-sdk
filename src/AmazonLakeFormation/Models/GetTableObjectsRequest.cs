using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record GetTableObjectsRequest
{
    /// <summary>
    /// The catalog containing the governed table. Defaults to the caller’s account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CatalogId")]
    public string? CatalogId { get; init; }

    /// <summary>
    /// The database containing the governed table.
    /// </summary>
    [JsonPropertyName("DatabaseName")]
    public required string DatabaseName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The governed table for which to retrieve objects.
    /// </summary>
    [JsonPropertyName("TableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The transaction ID at which to read the governed table contents. If this transaction has aborted, an error is returned. If not set, defaults to the most recent committed transaction. Cannot be specified along with QueryAsOfTime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransactionId")]
    public string? TransactionId { get; init; }

    /// <summary>
    /// The time as of when to read the governed table contents. If not set, the most recent transaction commit time is used. Cannot be specified along with TransactionId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryAsOfTime")]
    public DateTimeOffset? QueryAsOfTime { get; init; }

    /// <summary>
    /// A predicate to filter the objects returned based on the partition keys defined in the governed table. The comparison operators supported are: =, &gt;, =, The logical operators supported are: AND The data types supported are integer, long, date(yyyy-MM-dd), timestamp(yyyy-MM-dd HH:mm:ssXXX or yyyy-MM-dd HH:mm:ss"), string and decimal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartitionPredicate")]
    public string? PartitionPredicate { get; init; }

    /// <summary>
    /// Specifies how many values to return in a page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// A continuation token if this is not the first call to retrieve these objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
