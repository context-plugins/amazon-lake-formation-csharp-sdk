using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record RegisterResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource that you want to register.
    /// </summary>
    [JsonPropertyName("ResourceArn")]
    public required string ResourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Designates an Identity and Access Management (IAM) service-linked role by registering this role with the Data Catalog. A service-linked role is a unique type of IAM role that is linked directly to Lake Formation. For more information, see Using Service-Linked Roles for Lake Formation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseServiceLinkedRole")]
    public bool? UseServiceLinkedRole { get; init; }

    /// <summary>
    /// The identifier for the role that registers the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// Whether or not the resource is a federated resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WithFederation")]
    public bool? WithFederation { get; init; }

    /// <summary>
    /// Specifies whether the data access of tables pointing to the location can be managed by both Lake Formation permissions as well as Amazon S3 bucket policies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HybridAccessEnabled")]
    public bool? HybridAccessEnabled { get; init; }

    /// <summary>
    /// Grants the calling principal the permissions to perform all supported Lake Formation operations on the registered data location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WithPrivilegedAccess")]
    public bool? WithPrivilegedAccess { get; init; }

    /// <summary>
    /// The Amazon Web Services account that owns the Glue tables associated with specific Amazon S3 locations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpectedResourceOwnerAccount")]
    public string? ExpectedResourceOwnerAccount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
