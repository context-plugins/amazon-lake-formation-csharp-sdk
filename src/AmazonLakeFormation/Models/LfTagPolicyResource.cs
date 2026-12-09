using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models.Enums;

namespace AmazonLakeFormation.Models;

public record LfTagPolicyResource
{
    /// <summary>
    /// The identifier for the Data Catalog. By default, the account ID. The Data Catalog is the persistent metadata store. It contains database definitions, table definitions, and other control information to manage your Lake Formation environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CatalogId")]
    public string? CatalogId { get; init; }

    /// <summary>
    /// The resource type for which the LF-tag policy applies.
    /// </summary>
    [JsonPropertyName("ResourceType")]
    public required ResourceType ResourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of LF-tag conditions or a saved expression that apply to the resource's LF-tag policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Expression")]
    public IReadOnlyList<LfTag>? Expression { get; init; }

    /// <summary>
    /// If provided, permissions are granted to the Data Catalog resources whose assigned LF-Tags match the expression body of the saved expression under the provided ExpressionName.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpressionName")]
    public string? ExpressionName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LfTagPolicyResource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CatalogId.ValueEquals(other.CatalogId)
            && ResourceType.ValueEquals(other.ResourceType)
            && Expression.ValueEquals(other.Expression)
            && ExpressionName.ValueEquals(other.ExpressionName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CatalogId);
        hash.AddValue(ResourceType);
        hash.AddValue(Expression);
        hash.AddValue(ExpressionName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
