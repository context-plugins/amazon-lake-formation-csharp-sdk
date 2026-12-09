using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Enum;

namespace AmazonLakeFormation.Models.Enums;

/// <summary>
/// A filter indicating the status of transactions to return. Options are ALL | COMPLETED | COMMITTED | ABORTED | ACTIVE. The default is ALL.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusFilter>))]
public sealed class StatusFilter : OpenStringEnum<StatusFilter>
{
    private StatusFilter(string value) : base(value)
    {
    }

    public static readonly StatusFilter All = new("ALL");

    public static readonly StatusFilter Completed = new("COMPLETED");

    public static readonly StatusFilter Active = new("ACTIVE");

    public static readonly StatusFilter Committed = new("COMMITTED");

    public static readonly StatusFilter Aborted = new("ABORTED");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onCompleted,
        Func<TResult> onActive,
        Func<TResult> onCommitted,
        Func<TResult> onAborted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Completed => onCompleted(),
            _ when this == Active => onActive(),
            _ when this == Committed => onCommitted(),
            _ when this == Aborted => onAborted(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll,
        Action onCompleted,
        Action onActive,
        Action onCommitted,
        Action onAborted,
        Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Completed) onCompleted();
        else if (this == Active) onActive();
        else if (this == Committed) onCommitted();
        else if (this == Aborted) onAborted();
        else otherwise(Value);
    }
}
