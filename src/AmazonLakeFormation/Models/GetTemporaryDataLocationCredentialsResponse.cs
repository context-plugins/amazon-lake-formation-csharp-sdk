using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models.Enums;

namespace AmazonLakeFormation.Models;

public record GetTemporaryDataLocationCredentialsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Credentials")]
    public TemporaryCredentials? Credentials { get; init; }

    /// <summary>
    /// Refers to the Amazon S3 locations that can be accessed through the GetTemporaryCredentialsForLocation API operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessibleDataLocations")]
    public IReadOnlyList<string>? AccessibleDataLocations { get; init; }

    /// <summary>
    /// The credential scope is determined by the caller's Lake Formation permission on the associated table. Credential scope can be either: READ - Provides read-only access to the data location. READ_WRITE - Provides both read and write access to the data location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CredentialsScope")]
    public CredentialsScope? CredentialsScope { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetTemporaryDataLocationCredentialsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Credentials.ValueEquals(other.Credentials)
            && AccessibleDataLocations.ValueEquals(other.AccessibleDataLocations)
            && CredentialsScope.ValueEquals(other.CredentialsScope)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Credentials);
        hash.AddValue(AccessibleDataLocations);
        hash.AddValue(CredentialsScope);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
