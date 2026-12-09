using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record AddObjectInput
{
    /// <summary>
    /// The Amazon S3 location of the object.
    /// </summary>
    [JsonPropertyName("Uri")]
    public required string Uri
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon S3 ETag of the object. Returned by GetTableObjects for validation and used to identify changes to the underlying data.
    /// </summary>
    [JsonPropertyName("ETag")]
    public required string ETag
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The size of the Amazon S3 object in bytes.
    /// </summary>
    [JsonPropertyName("Size")]
    public required int Size { get; init; }

    /// <summary>
    /// A list of partition values for the object. A value must be specified for each partition key associated with the table. The supported data types are integer, long, date(yyyy-MM-dd), timestamp(yyyy-MM-dd HH:mm:ssXXX or yyyy-MM-dd HH:mm:ss"), string and decimal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartitionValues")]
    public IReadOnlyList<string>? PartitionValues { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddObjectInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Uri.ValueEquals(other.Uri)
            && ETag.ValueEquals(other.ETag)
            && Size.ValueEquals(other.Size)
            && PartitionValues.ValueEquals(other.PartitionValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Uri);
        hash.AddValue(ETag);
        hash.AddValue(Size);
        hash.AddValue(PartitionValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
