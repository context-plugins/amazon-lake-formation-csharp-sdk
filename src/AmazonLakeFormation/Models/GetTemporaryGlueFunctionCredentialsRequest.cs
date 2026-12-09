using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Models;

public record GetTemporaryGlueFunctionCredentialsRequest
{
    /// <summary>
    /// The ARN of the user-defined function whose artifacts you want to download, in the format arn:aws:glue:region:account-id:userDefinedFunction/database-name/function-name .
    /// </summary>
    [JsonPropertyName("UserDefinedFunctionArn")]
    public required string UserDefinedFunctionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuditContext")]
    public AuditContext? AuditContext { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
