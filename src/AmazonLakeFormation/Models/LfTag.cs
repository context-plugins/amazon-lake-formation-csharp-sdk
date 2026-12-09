using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record LfTag
{
    /// <summary>
    /// The key-name for the LF-tag.
    /// </summary>
    [JsonPropertyName("TagKey")]
    public required string TagKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of possible values an attribute can take. The maximum number of values that can be defined for a LF-Tag is 1000. A single API call supports 50 values. You can use multiple API calls to add more values.
    /// </summary>
    [JsonPropertyName("TagValues")]
    public required IReadOnlyList<string> TagValues
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LfTag? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TagKey.ValueEquals(other.TagKey)
            && TagValues.ValueEquals(other.TagValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TagKey);
        hash.AddValue(TagValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
