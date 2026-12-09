using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models.Enums;

namespace AmazonLakeFormation.Models;

public record BatchPermissionsRequestEntry
{
    /// <summary>
    /// A unique identifier for the batch permissions request entry.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Principal")]
    public DataLakePrincipal? Principal { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Resource")]
    public Resource? Resource { get; init; }

    /// <summary>
    /// The permissions to be granted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Permissions")]
    public IReadOnlyList<Permission>? Permissions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Condition")]
    public Condition? Condition { get; init; }

    /// <summary>
    /// Indicates if the option to pass permissions is granted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PermissionsWithGrantOption")]
    public IReadOnlyList<PermissionsWithGrantOption>? PermissionsWithGrantOption { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchPermissionsRequestEntry? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Principal.ValueEquals(other.Principal)
            && Resource.ValueEquals(other.Resource)
            && Permissions.ValueEquals(other.Permissions)
            && Condition.ValueEquals(other.Condition)
            && PermissionsWithGrantOption.ValueEquals(other.PermissionsWithGrantOption)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Principal);
        hash.AddValue(Resource);
        hash.AddValue(Permissions);
        hash.AddValue(Condition);
        hash.AddValue(PermissionsWithGrantOption);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
