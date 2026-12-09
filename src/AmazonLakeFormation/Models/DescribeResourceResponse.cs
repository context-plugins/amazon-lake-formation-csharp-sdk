using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record DescribeResourceResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceInfo")]
    public ResourceInfo? ResourceInfo { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
