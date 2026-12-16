using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record AnyResource
{
    /// <summary>
    /// The ID of the Data Catalog. By default, it's your account ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CatalogId")]
    public string? CatalogId { get; init; }

    /// <summary>
    /// The type of resource that the grant covers. The only supported value is TABLE.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("ResourceType")]
    public string ResourceType { get; private init; } = "TABLE";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
