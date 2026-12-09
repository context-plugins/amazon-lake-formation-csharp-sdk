using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record GetWorkUnitsResponse
{
    /// <summary>
    /// A continuation token for paginating the returned list of tokens, returned if the current segment of the list is not the last.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The ID of the plan query operation.
    /// </summary>
    [JsonPropertyName("QueryId")]
    public required string QueryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A WorkUnitRangeList object that specifies the valid range of work unit IDs for querying the execution service.
    /// </summary>
    [JsonPropertyName("WorkUnitRanges")]
    public required IReadOnlyList<WorkUnitRange> WorkUnitRanges
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetWorkUnitsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && QueryId.ValueEquals(other.QueryId)
            && WorkUnitRanges.ValueEquals(other.WorkUnitRanges)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(QueryId);
        hash.AddValue(WorkUnitRanges);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
