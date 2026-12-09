using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record DescribeLakeFormationIdentityCenterConfigurationResponse
{
    /// <summary>
    /// The identifier for the Data Catalog. By default, the account ID. The Data Catalog is the persistent metadata store. It contains database definitions, table definitions, and other control information to manage your Lake Formation environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CatalogId")]
    public string? CatalogId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceArn")]
    public string? InstanceArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Lake Formation application integrated with IAM Identity Center.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationArn")]
    public string? ApplicationArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExternalFiltering")]
    public ExternalFilteringConfiguration? ExternalFiltering { get; init; }

    /// <summary>
    /// A list of Amazon Web Services account IDs or Amazon Web Services organization/organizational unit ARNs that are allowed to access data managed by Lake Formation. If the ShareRecipients list includes valid values, a resource share is created with the principals you want to have access to the resources as the ShareRecipients. If the ShareRecipients value is null or the list is empty, no resource share is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShareRecipients")]
    public IReadOnlyList<DataLakePrincipal>? ShareRecipients { get; init; }

    /// <summary>
    /// A list of service integrations for enabling trusted identity propagation with external services such as Redshift.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceIntegrations")]
    public IReadOnlyList<ServiceIntegrationUnion>? ServiceIntegrations { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the RAM share.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceShare")]
    public string? ResourceShare { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeLakeFormationIdentityCenterConfigurationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CatalogId.ValueEquals(other.CatalogId)
            && InstanceArn.ValueEquals(other.InstanceArn)
            && ApplicationArn.ValueEquals(other.ApplicationArn)
            && ExternalFiltering.ValueEquals(other.ExternalFiltering)
            && ShareRecipients.ValueEquals(other.ShareRecipients)
            && ServiceIntegrations.ValueEquals(other.ServiceIntegrations)
            && ResourceShare.ValueEquals(other.ResourceShare)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CatalogId);
        hash.AddValue(InstanceArn);
        hash.AddValue(ApplicationArn);
        hash.AddValue(ExternalFiltering);
        hash.AddValue(ShareRecipients);
        hash.AddValue(ServiceIntegrations);
        hash.AddValue(ResourceShare);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
