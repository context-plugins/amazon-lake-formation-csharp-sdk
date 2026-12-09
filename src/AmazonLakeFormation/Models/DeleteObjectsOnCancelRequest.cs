using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record DeleteObjectsOnCancelRequest
{
    /// <summary>
    /// The Glue data catalog that contains the governed table. Defaults to the current account ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CatalogId")]
    public string? CatalogId { get; init; }

    /// <summary>
    /// The database that contains the governed table.
    /// </summary>
    [JsonPropertyName("DatabaseName")]
    public required string DatabaseName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the governed table.
    /// </summary>
    [JsonPropertyName("TableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ID of the transaction that the writes occur in.
    /// </summary>
    [JsonPropertyName("TransactionId")]
    public required string TransactionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of VirtualObject structures, which indicates the Amazon S3 objects to be deleted if the transaction cancels.
    /// </summary>
    [JsonPropertyName("Objects")]
    public required IReadOnlyList<VirtualObject> Objects
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeleteObjectsOnCancelRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CatalogId.ValueEquals(other.CatalogId)
            && DatabaseName.ValueEquals(other.DatabaseName)
            && TableName.ValueEquals(other.TableName)
            && TransactionId.ValueEquals(other.TransactionId)
            && Objects.ValueEquals(other.Objects)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CatalogId);
        hash.AddValue(DatabaseName);
        hash.AddValue(TableName);
        hash.AddValue(TransactionId);
        hash.AddValue(Objects);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
