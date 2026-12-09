using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record ServiceIntegrationUnion
{
    /// <summary>
    /// Redshift service integration configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Redshift")]
    public IReadOnlyList<RedshiftScopeUnion>? Redshift { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceIntegrationUnion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Redshift.ValueEquals(other.Redshift)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Redshift);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
