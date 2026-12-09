using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Extensions;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models.Enums;

namespace AmazonLakeFormation.Models;

public record StorageOptimizer
{
    /// <summary>
    /// The specific type of storage optimizer. The supported value is compaction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageOptimizerType")]
    public StorageOptimizerType? StorageOptimizerType { get; init; }

    /// <summary>
    /// A map of the storage optimizer configuration. Currently contains only one key-value pair: is_enabled indicates true or false for acceleration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Config")]
    public IReadOnlyDictionary<string, string>? Config
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A message that contains information about any error (if present). When an acceleration result has an enabled status, the error message is empty. When an acceleration result has a disabled status, the message describes an error or simply indicates "disabled by the user".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorMessage")]
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// A message that contains information about any warnings (if present).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Warnings")]
    public string? Warnings { get; init; }

    /// <summary>
    /// When an acceleration result has an enabled status, contains the details of the last job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastRunDetails")]
    public string? LastRunDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StorageOptimizer? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StorageOptimizerType.ValueEquals(other.StorageOptimizerType)
            && Config.ValueEquals(other.Config)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && Warnings.ValueEquals(other.Warnings)
            && LastRunDetails.ValueEquals(other.LastRunDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StorageOptimizerType);
        hash.AddValue(Config);
        hash.AddValue(ErrorMessage);
        hash.AddValue(Warnings);
        hash.AddValue(LastRunDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
