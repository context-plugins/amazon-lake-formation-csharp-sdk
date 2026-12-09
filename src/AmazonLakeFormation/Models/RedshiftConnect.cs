using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models.Enums;

namespace AmazonLakeFormation.Models;

public record RedshiftConnect
{
    /// <summary>
    /// The authorization status for Redshift Connect. Valid values are ENABLED or DISABLED.
    /// </summary>
    [JsonPropertyName("Authorization")]
    public required Authorization Authorization
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
