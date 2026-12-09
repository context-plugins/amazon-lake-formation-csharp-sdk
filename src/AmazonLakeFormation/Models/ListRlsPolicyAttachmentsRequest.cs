using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record ListRlsPolicyAttachmentsRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Resource")]
    public Resource? Resource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Principal")]
    public DataLakePrincipal? Principal { get; init; }

    /// <summary>
    /// If specified, returns only the attachments for the row-level security policy with this name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyName")]
    public string? PolicyName { get; init; }

    /// <summary>
    /// The maximum number of attachments to return in a single response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// A continuation token, if this is a continuation call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
