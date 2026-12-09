using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record LfTagExpression
{
    /// <summary>
    /// The name for saved the LF-Tag expression.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// A structure that contains information about the LF-Tag expression.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The identifier for the Data Catalog. By default, the account ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CatalogId")]
    public string? CatalogId { get; init; }

    /// <summary>
    /// A logical expression composed of one or more LF-Tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Expression")]
    public IReadOnlyList<LfTag>? Expression { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LfTagExpression? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && CatalogId.ValueEquals(other.CatalogId)
            && Expression.ValueEquals(other.Expression)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(CatalogId);
        hash.AddValue(Expression);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
