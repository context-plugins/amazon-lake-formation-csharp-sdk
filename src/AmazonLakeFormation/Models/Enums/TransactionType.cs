using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Enum;

namespace AmazonLakeFormation.Models.Enums;

/// <summary>
/// Indicates whether this transaction should be read only or read and write. Writes made using a read-only transaction ID will be rejected. Read-only transactions do not need to be committed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TransactionType>))]
public sealed class TransactionType : OpenStringEnum<TransactionType>
{
    private TransactionType(string value) : base(value)
    {
    }

    public static readonly TransactionType ReadAndWrite = new("READ_AND_WRITE");

    public static readonly TransactionType ReadOnly = new("READ_ONLY");

    public TResult Match<TResult>(Func<TResult> onReadAndWrite,
        Func<TResult> onReadOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ReadAndWrite => onReadAndWrite(),
            _ when this == ReadOnly => onReadOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onReadAndWrite, Action onReadOnly, Action<string> otherwise)
    {
        if (this == ReadAndWrite) onReadAndWrite();
        else if (this == ReadOnly) onReadOnly();
        else otherwise(Value);
    }
}
