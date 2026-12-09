using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models.Enums;

namespace AmazonLakeFormation.Models;

public record GetTemporaryGluePartitionCredentialsRequest
{
    /// <summary>
    /// The ARN of the partitions' table.
    /// </summary>
    [JsonPropertyName("TableArn")]
    public required string TableArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Partition")]
    public required PartitionValueList Partition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Filters the request based on the user having been granted a list of specified permissions on the requested resource(s).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Permissions")]
    public IReadOnlyList<Permission>? Permissions { get; init; }

    /// <summary>
    /// The time period, between 900 and 21,600 seconds, for the timeout of the temporary credentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DurationSeconds")]
    public int? DurationSeconds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuditContext")]
    public AuditContext? AuditContext { get; init; }

    /// <summary>
    /// A list of supported permission types for the partition. Valid values are COLUMN_PERMISSION and CELL_FILTER_PERMISSION.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedPermissionTypes")]
    public IReadOnlyList<SupportedPermissionType>? SupportedPermissionTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetTemporaryGluePartitionCredentialsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TableArn.ValueEquals(other.TableArn)
            && Partition.ValueEquals(other.Partition)
            && Permissions.ValueEquals(other.Permissions)
            && DurationSeconds.ValueEquals(other.DurationSeconds)
            && AuditContext.ValueEquals(other.AuditContext)
            && SupportedPermissionTypes.ValueEquals(other.SupportedPermissionTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TableArn);
        hash.AddValue(Partition);
        hash.AddValue(Permissions);
        hash.AddValue(DurationSeconds);
        hash.AddValue(AuditContext);
        hash.AddValue(SupportedPermissionTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
