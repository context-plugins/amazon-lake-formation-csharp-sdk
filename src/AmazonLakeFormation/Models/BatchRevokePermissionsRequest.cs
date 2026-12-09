using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record BatchRevokePermissionsRequest
{
    /// <summary>
    /// The identifier for the Data Catalog. By default, the account ID. The Data Catalog is the persistent metadata store. It contains database definitions, table definitions, and other control information to manage your Lake Formation environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CatalogId")]
    public string? CatalogId { get; init; }

    /// <summary>
    /// A list of up to 20 entries for resource permissions to be revoked by batch operation to the principal.
    /// </summary>
    [JsonPropertyName("Entries")]
    public required IReadOnlyList<BatchPermissionsRequestEntry> Entries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchRevokePermissionsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CatalogId.ValueEquals(other.CatalogId)
            && Entries.ValueEquals(other.Entries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CatalogId);
        hash.AddValue(Entries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
