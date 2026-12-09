using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record WorkUnitRange
{
    /// <summary>
    /// Defines the maximum work unit ID in the range. The maximum value is inclusive.
    /// </summary>
    [JsonPropertyName("WorkUnitIdMax")]
    public required int WorkUnitIdMax { get; init; }

    /// <summary>
    /// Defines the minimum work unit ID in the range.
    /// </summary>
    [JsonPropertyName("WorkUnitIdMin")]
    public required int WorkUnitIdMin { get; init; }

    /// <summary>
    /// A work token used to query the execution service.
    /// </summary>
    [JsonPropertyName("WorkUnitToken")]
    public required string WorkUnitToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
