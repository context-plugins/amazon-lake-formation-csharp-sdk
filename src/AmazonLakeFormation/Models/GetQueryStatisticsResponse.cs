using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record GetQueryStatisticsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionStatistics")]
    public ExecutionStatistics? ExecutionStatistics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlanningStatistics")]
    public PlanningStatistics? PlanningStatistics { get; init; }

    /// <summary>
    /// The time that the query was submitted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuerySubmissionTime")]
    public DateTimeOffset? QuerySubmissionTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
