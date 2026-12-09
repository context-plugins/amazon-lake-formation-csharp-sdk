using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record GetGlueFunctionSessionContextRequest
{
    /// <summary>
    /// The ARNs of one or more user-defined functions to include in the session context, each in the format arn:aws:glue:region:account-id:userDefinedFunction/database-name/function-name .
    /// </summary>
    [JsonPropertyName("UserDefinedFunctionArns")]
    public required IReadOnlyList<string> UserDefinedFunctionArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of seconds the session context is valid. The default is 86,400 (24 hours).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DurationSeconds")]
    public int? DurationSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetGlueFunctionSessionContextRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UserDefinedFunctionArns.ValueEquals(other.UserDefinedFunctionArns)
            && DurationSeconds.ValueEquals(other.DurationSeconds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UserDefinedFunctionArns);
        hash.AddValue(DurationSeconds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
