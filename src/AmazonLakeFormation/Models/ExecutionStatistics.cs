using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record ExecutionStatistics
{
    /// <summary>
    /// The average time the request took to be executed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AverageExecutionTimeMillis")]
    public int? AverageExecutionTimeMillis { get; init; }

    /// <summary>
    /// The amount of data that was scanned in bytes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataScannedBytes")]
    public int? DataScannedBytes { get; init; }

    /// <summary>
    /// The number of work units executed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkUnitsExecutedCount")]
    public int? WorkUnitsExecutedCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
