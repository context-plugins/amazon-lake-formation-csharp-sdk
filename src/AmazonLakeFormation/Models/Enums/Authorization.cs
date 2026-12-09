using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Enum;

namespace AmazonLakeFormation.Models.Enums;

/// <summary>
/// The authorization status for Redshift Connect. Valid values are ENABLED or DISABLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Authorization>))]
public sealed class Authorization : OpenStringEnum<Authorization>
{
    private Authorization(string value) : base(value)
    {
    }

    public static readonly Authorization Enabled = new("ENABLED");

    public static readonly Authorization Disabled = new("DISABLED");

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
