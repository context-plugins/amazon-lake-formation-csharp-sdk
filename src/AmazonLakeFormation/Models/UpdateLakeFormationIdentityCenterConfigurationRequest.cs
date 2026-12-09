using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models.Enums;

namespace AmazonLakeFormation.Models;

public record UpdateLakeFormationIdentityCenterConfigurationRequest
{
    /// <summary>
    /// The identifier for the Data Catalog. By default, the account ID. The Data Catalog is the persistent metadata store. It contains database definitions, table definitions, view definitions, and other control information to manage your Lake Formation environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CatalogId")]
    public string? CatalogId { get; init; }

    /// <summary>
    /// A list of Amazon Web Services account IDs or Amazon Web Services organization/organizational unit ARNs that are allowed to access to access data managed by Lake Formation. If the ShareRecipients list includes valid values, then the resource share is updated with the principals you want to have access to the resources. If the ShareRecipients value is null, both the list of share recipients and the resource share remain unchanged. If the ShareRecipients value is an empty list, then the existing share recipients list will be cleared, and the resource share will be deleted.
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
    /// Allows to enable or disable the IAM Identity Center connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationStatus")]
    public ApplicationStatus? ApplicationStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExternalFiltering")]
    public ExternalFilteringConfiguration? ExternalFiltering { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateLakeFormationIdentityCenterConfigurationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CatalogId.ValueEquals(other.CatalogId)
            && ShareRecipients.ValueEquals(other.ShareRecipients)
            && ServiceIntegrations.ValueEquals(other.ServiceIntegrations)
            && ApplicationStatus.ValueEquals(other.ApplicationStatus)
            && ExternalFiltering.ValueEquals(other.ExternalFiltering)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CatalogId);
        hash.AddValue(ShareRecipients);
        hash.AddValue(ServiceIntegrations);
        hash.AddValue(ApplicationStatus);
        hash.AddValue(ExternalFiltering);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
