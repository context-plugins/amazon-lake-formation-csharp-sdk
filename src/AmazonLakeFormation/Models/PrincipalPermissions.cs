using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models.Enums;

namespace AmazonLakeFormation.Models;

public record PrincipalPermissions
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Principal")]
    public DataLakePrincipal? Principal { get; init; }

    /// <summary>
    /// The permissions that are granted to the principal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Permissions")]
    public IReadOnlyList<Permission>? Permissions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PrincipalPermissions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Principal.ValueEquals(other.Principal)
            && Permissions.ValueEquals(other.Permissions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Principal);
        hash.AddValue(Permissions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
