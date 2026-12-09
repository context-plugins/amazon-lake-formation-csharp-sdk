using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record ColumnLfTag
{
    /// <summary>
    /// The name of a column resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The LF-tags attached to a column resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LFTags")]
    public IReadOnlyList<LfTagPair>? LfTags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ColumnLfTag? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && LfTags.ValueEquals(other.LfTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(LfTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
