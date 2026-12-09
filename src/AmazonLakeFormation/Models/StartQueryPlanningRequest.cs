using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record StartQueryPlanningRequest
{
    [JsonPropertyName("QueryPlanningContext")]
    public required QueryPlanningContext QueryPlanningContext
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A PartiQL query statement used as an input to the planner service.
    /// </summary>
    [JsonPropertyName("QueryString")]
    public required string QueryString
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
