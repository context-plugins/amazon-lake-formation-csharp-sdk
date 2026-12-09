using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models.Enums;

namespace AmazonLakeFormation.Models;

public record FilterCondition
{
    /// <summary>
    /// The field to filter in the filter condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Field")]
    public Field? Field { get; init; }

    /// <summary>
    /// The comparison operator used in the filter condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComparisonOperator")]
    public ComparisonOperator? ComparisonOperator { get; init; }

    /// <summary>
    /// A string with values used in evaluating the filter condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StringValueList")]
    public IReadOnlyList<string>? StringValueList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FilterCondition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Field.ValueEquals(other.Field)
            && ComparisonOperator.ValueEquals(other.ComparisonOperator)
            && StringValueList.ValueEquals(other.StringValueList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Field);
        hash.AddValue(ComparisonOperator);
        hash.AddValue(StringValueList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
