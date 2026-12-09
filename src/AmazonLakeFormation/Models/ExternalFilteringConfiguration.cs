using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models.Enums;

namespace AmazonLakeFormation.Models;

public record ExternalFilteringConfiguration
{
    /// <summary>
    /// Allows to enable or disable the third-party applications that are allowed to access data managed by Lake Formation.
    /// </summary>
    [JsonPropertyName("Status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of third-party application ARNs integrated with Lake Formation.
    /// </summary>
    [JsonPropertyName("AuthorizedTargets")]
    public required IReadOnlyList<string> AuthorizedTargets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExternalFilteringConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && AuthorizedTargets.ValueEquals(other.AuthorizedTargets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(AuthorizedTargets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
