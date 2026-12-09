using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models.Enums;

namespace AmazonLakeFormation.Models;

public record RevokePermissionsRequest
{
    /// <summary>
    /// The identifier for the Data Catalog. By default, the account ID. The Data Catalog is the persistent metadata store. It contains database definitions, table definitions, and other control information to manage your Lake Formation environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CatalogId")]
    public string? CatalogId { get; init; }

    [JsonPropertyName("Principal")]
    public required DataLakePrincipal Principal
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Resource")]
    public required Resource Resource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The permissions revoked to the principal on the resource. For information about permissions, see Security and Access Control to Metadata and Data.
    /// </summary>
    [JsonPropertyName("Permissions")]
    public required IReadOnlyList<Permission> Permissions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Condition")]
    public Condition? Condition { get; init; }

    /// <summary>
    /// Indicates a list of permissions for which to revoke the grant option allowing the principal to pass permissions to other principals.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PermissionsWithGrantOption")]
    public IReadOnlyList<PermissionsWithGrantOption>? PermissionsWithGrantOption { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RevokePermissionsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CatalogId.ValueEquals(other.CatalogId)
            && Principal.ValueEquals(other.Principal)
            && Resource.ValueEquals(other.Resource)
            && Permissions.ValueEquals(other.Permissions)
            && Condition.ValueEquals(other.Condition)
            && PermissionsWithGrantOption.ValueEquals(other.PermissionsWithGrantOption)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CatalogId);
        hash.AddValue(Principal);
        hash.AddValue(Resource);
        hash.AddValue(Permissions);
        hash.AddValue(Condition);
        hash.AddValue(PermissionsWithGrantOption);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
