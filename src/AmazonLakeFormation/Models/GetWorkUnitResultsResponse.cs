using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record GetWorkUnitResultsResponse
{
    /// <summary>
    /// Rows returned from the GetWorkUnitResults operation as a stream of Apache Arrow v1.0 messages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultStream")]
    public string? ResultStream { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
