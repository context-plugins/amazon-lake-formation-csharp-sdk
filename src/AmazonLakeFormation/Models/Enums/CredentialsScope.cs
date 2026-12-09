using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Enum;

namespace AmazonLakeFormation.Models.Enums;

/// <summary>
/// The credential scope is determined by the caller's Lake Formation permission on the associated table. Credential scope can be either: READ - Provides read-only access to the data location. READ_WRITE - Provides both read and write access to the data location.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CredentialsScope>))]
public sealed class CredentialsScope : OpenStringEnum<CredentialsScope>
{
    private CredentialsScope(string value) : base(value)
    {
    }

    public static readonly CredentialsScope Read = new("READ");

    public static readonly CredentialsScope Readwrite = new("READWRITE");

    public TResult Match<TResult>(Func<TResult> onRead, Func<TResult> onReadwrite, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Read => onRead(),
            _ when this == Readwrite => onReadwrite(),
            _ => otherwise(Value)
        };

    public void Match(Action onRead, Action onReadwrite, Action<string> otherwise)
    {
        if (this == Read) onRead();
        else if (this == Readwrite) onReadwrite();
        else otherwise(Value);
    }
}
