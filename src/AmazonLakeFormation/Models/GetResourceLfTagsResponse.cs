using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record GetResourceLfTagsResponse
{
    /// <summary>
    /// A list of LF-tags applied to a database resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LFTagOnDatabase")]
    public IReadOnlyList<LfTagPair>? LfTagOnDatabase { get; init; }

    /// <summary>
    /// A list of LF-tags applied to a table resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LFTagsOnTable")]
    public IReadOnlyList<LfTagPair>? LfTagsOnTable { get; init; }

    /// <summary>
    /// A list of LF-tags applied to a column resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LFTagsOnColumns")]
    public IReadOnlyList<ColumnLfTag>? LfTagsOnColumns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetResourceLfTagsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LfTagOnDatabase.ValueEquals(other.LfTagOnDatabase)
            && LfTagsOnTable.ValueEquals(other.LfTagsOnTable)
            && LfTagsOnColumns.ValueEquals(other.LfTagsOnColumns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LfTagOnDatabase);
        hash.AddValue(LfTagsOnTable);
        hash.AddValue(LfTagsOnColumns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
