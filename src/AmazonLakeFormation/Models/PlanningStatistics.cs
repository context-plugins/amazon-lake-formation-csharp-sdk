using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record PlanningStatistics
{
    /// <summary>
    /// An estimate of the data that was scanned in bytes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EstimatedDataToScanBytes")]
    public int? EstimatedDataToScanBytes { get; init; }

    /// <summary>
    /// The time that it took to process the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlanningTimeMillis")]
    public int? PlanningTimeMillis { get; init; }

    /// <summary>
    /// The time the request was in queue to be processed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueueTimeMillis")]
    public int? QueueTimeMillis { get; init; }

    /// <summary>
    /// The number of work units generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkUnitsGeneratedCount")]
    public int? WorkUnitsGeneratedCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
