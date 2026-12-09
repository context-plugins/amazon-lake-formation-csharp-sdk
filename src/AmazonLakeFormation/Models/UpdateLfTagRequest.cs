using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record UpdateLfTagRequest
{
    /// <summary>
    /// The identifier for the Data Catalog. By default, the account ID. The Data Catalog is the persistent metadata store. It contains database definitions, table definitions, and other control information to manage your Lake Formation environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CatalogId")]
    public string? CatalogId { get; init; }

    /// <summary>
    /// The key-name for the LF-tag for which to add or delete values.
    /// </summary>
    [JsonPropertyName("TagKey")]
    public required string TagKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of LF-tag values to delete from the LF-tag.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagValuesToDelete")]
    public IReadOnlyList<string>? TagValuesToDelete { get; init; }

    /// <summary>
    /// A list of LF-tag values to add from the LF-tag.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagValuesToAdd")]
    public IReadOnlyList<string>? TagValuesToAdd { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateLfTagRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CatalogId.ValueEquals(other.CatalogId)
            && TagKey.ValueEquals(other.TagKey)
            && TagValuesToDelete.ValueEquals(other.TagValuesToDelete)
            && TagValuesToAdd.ValueEquals(other.TagValuesToAdd)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CatalogId);
        hash.AddValue(TagKey);
        hash.AddValue(TagValuesToDelete);
        hash.AddValue(TagValuesToAdd);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
