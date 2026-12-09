using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record PartitionObjects
{
    /// <summary>
    /// A list of partition values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartitionValues")]
    public IReadOnlyList<string>? PartitionValues { get; init; }

    /// <summary>
    /// A list of table objects
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Objects")]
    public IReadOnlyList<TableObject>? Objects { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PartitionObjects? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PartitionValues.ValueEquals(other.PartitionValues)
            && Objects.ValueEquals(other.Objects)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PartitionValues);
        hash.AddValue(Objects);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
