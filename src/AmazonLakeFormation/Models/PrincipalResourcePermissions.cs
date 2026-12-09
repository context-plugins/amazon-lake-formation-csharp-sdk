using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models.Enums;

namespace AmazonLakeFormation.Models;

public record PrincipalResourcePermissions
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Principal")]
    public DataLakePrincipal? Principal { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Resource")]
    public Resource? Resource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Condition")]
    public Condition? Condition { get; init; }

    /// <summary>
    /// The permissions to be granted or revoked on the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Permissions")]
    public IReadOnlyList<Permission>? Permissions { get; init; }

    /// <summary>
    /// Indicates whether to grant the ability to grant permissions (as a subset of permissions granted).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PermissionsWithGrantOption")]
    public IReadOnlyList<PermissionsWithGrantOption>? PermissionsWithGrantOption { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalDetails")]
    public DetailsMap? AdditionalDetails { get; init; }

    /// <summary>
    /// The date and time when the resource was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdated")]
    public DateTimeOffset? LastUpdated { get; init; }

    /// <summary>
    /// The user who updated the record.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedBy")]
    public string? LastUpdatedBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PrincipalResourcePermissions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Principal.ValueEquals(other.Principal)
            && Resource.ValueEquals(other.Resource)
            && Condition.ValueEquals(other.Condition)
            && Permissions.ValueEquals(other.Permissions)
            && PermissionsWithGrantOption.ValueEquals(other.PermissionsWithGrantOption)
            && AdditionalDetails.ValueEquals(other.AdditionalDetails)
            && LastUpdated.ValueEquals(other.LastUpdated)
            && LastUpdatedBy.ValueEquals(other.LastUpdatedBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Principal);
        hash.AddValue(Resource);
        hash.AddValue(Condition);
        hash.AddValue(Permissions);
        hash.AddValue(PermissionsWithGrantOption);
        hash.AddValue(AdditionalDetails);
        hash.AddValue(LastUpdated);
        hash.AddValue(LastUpdatedBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
