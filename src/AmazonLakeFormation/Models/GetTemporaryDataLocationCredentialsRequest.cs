using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models.Enums;

namespace AmazonLakeFormation.Models;

public record GetTemporaryDataLocationCredentialsRequest
{
    /// <summary>
    /// The time period, between 900 and 43,200 seconds, for the timeout of the temporary credentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DurationSeconds")]
    public int? DurationSeconds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuditContext")]
    public AuditContext? AuditContext { get; init; }

    /// <summary>
    /// The Amazon S3 data location that you want to access.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataLocations")]
    public IReadOnlyList<string>? DataLocations { get; init; }

    /// <summary>
    /// The credential scope is determined by the caller's Lake Formation permission on the associated table. Credential scope can be either: READ - Provides read-only access to the data location. READ_WRITE - Provides both read and write access to the data location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CredentialsScope")]
    public CredentialsScope? CredentialsScope { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetTemporaryDataLocationCredentialsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DurationSeconds.ValueEquals(other.DurationSeconds)
            && AuditContext.ValueEquals(other.AuditContext)
            && DataLocations.ValueEquals(other.DataLocations)
            && CredentialsScope.ValueEquals(other.CredentialsScope)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DurationSeconds);
        hash.AddValue(AuditContext);
        hash.AddValue(DataLocations);
        hash.AddValue(CredentialsScope);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
