using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record DataCellsFilter
{
    /// <summary>
    /// The ID of the catalog to which the table belongs.
    /// </summary>
    [JsonPropertyName("TableCatalogId")]
    public required string TableCatalogId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A database in the Glue Data Catalog.
    /// </summary>
    [JsonPropertyName("DatabaseName")]
    public required string DatabaseName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A table in the database.
    /// </summary>
    [JsonPropertyName("TableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name given by the user to the data filter cell.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RowFilter")]
    public RowFilter? RowFilter { get; init; }

    /// <summary>
    /// A list of column names and/or nested column attributes. When specifying nested attributes, use a qualified dot (.) delimited format such as "address"."zip". Nested attributes within this list may not exceed a depth of 5.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ColumnNames")]
    public IReadOnlyList<string>? ColumnNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ColumnWildcard")]
    public ColumnWildcard? ColumnWildcard { get; init; }

    /// <summary>
    /// The ID of the data cells filter version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VersionId")]
    public string? VersionId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataCellsFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TableCatalogId.ValueEquals(other.TableCatalogId)
            && DatabaseName.ValueEquals(other.DatabaseName)
            && TableName.ValueEquals(other.TableName)
            && Name.ValueEquals(other.Name)
            && RowFilter.ValueEquals(other.RowFilter)
            && ColumnNames.ValueEquals(other.ColumnNames)
            && ColumnWildcard.ValueEquals(other.ColumnWildcard)
            && VersionId.ValueEquals(other.VersionId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TableCatalogId);
        hash.AddValue(DatabaseName);
        hash.AddValue(TableName);
        hash.AddValue(Name);
        hash.AddValue(RowFilter);
        hash.AddValue(ColumnNames);
        hash.AddValue(ColumnWildcard);
        hash.AddValue(VersionId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
