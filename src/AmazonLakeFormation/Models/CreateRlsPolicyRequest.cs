using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record CreateRlsPolicyRequest
{
    /// <summary>
    /// A unique name for the row-level security policy within the Data Catalog.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of columns that the filter expression references. These columns define the shape of the data that the policy can be attached to.
    /// </summary>
    [JsonPropertyName("AttachmentColumns")]
    public required IReadOnlyList<Column> AttachmentColumns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A filter predicate, written in a SQL-like syntax, that Lake Formation evaluates against each row. Only the rows for which the expression evaluates to true are returned to the principal.
    /// </summary>
    [JsonPropertyName("FilterExpression")]
    public required string FilterExpression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateRlsPolicyRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && AttachmentColumns.ValueEquals(other.AttachmentColumns)
            && FilterExpression.ValueEquals(other.FilterExpression)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(AttachmentColumns);
        hash.AddValue(FilterExpression);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
