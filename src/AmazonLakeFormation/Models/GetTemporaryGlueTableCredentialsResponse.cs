using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record GetTemporaryGlueTableCredentialsResponse
{
    /// <summary>
    /// The access key ID for the temporary credentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessKeyId")]
    public string? AccessKeyId { get; init; }

    /// <summary>
    /// The secret key for the temporary credentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretAccessKey")]
    public string? SecretAccessKey { get; init; }

    /// <summary>
    /// The session token for the temporary credentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionToken")]
    public string? SessionToken { get; init; }

    /// <summary>
    /// The date and time when the temporary credentials expire.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Expiration")]
    public DateTimeOffset? Expiration { get; init; }

    /// <summary>
    /// The Amazon S3 path for the temporary credentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VendedS3Path")]
    public IReadOnlyList<string>? VendedS3Path { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetTemporaryGlueTableCredentialsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccessKeyId.ValueEquals(other.AccessKeyId)
            && SecretAccessKey.ValueEquals(other.SecretAccessKey)
            && SessionToken.ValueEquals(other.SessionToken)
            && Expiration.ValueEquals(other.Expiration)
            && VendedS3Path.ValueEquals(other.VendedS3Path)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccessKeyId);
        hash.AddValue(SecretAccessKey);
        hash.AddValue(SessionToken);
        hash.AddValue(Expiration);
        hash.AddValue(VendedS3Path);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
