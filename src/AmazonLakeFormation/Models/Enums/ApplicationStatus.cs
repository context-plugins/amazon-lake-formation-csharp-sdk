using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Enum;

namespace AmazonLakeFormation.Models.Enums;

/// <summary>
/// Allows to enable or disable the IAM Identity Center connection.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApplicationStatus>))]
public sealed class ApplicationStatus : OpenStringEnum<ApplicationStatus>
{
    private ApplicationStatus(string value) : base(value)
    {
    }

    public static readonly ApplicationStatus Enabled = new("ENABLED");

    public static readonly ApplicationStatus Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
