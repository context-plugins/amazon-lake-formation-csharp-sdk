using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Enum;

namespace AmazonLakeFormation.Models.Enums;

/// <summary>
/// The status of the transaction.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TransactionStatus>))]
public sealed class TransactionStatus : OpenStringEnum<TransactionStatus>
{
    private TransactionStatus(string value) : base(value)
    {
    }

    public static readonly TransactionStatus Active = new("ACTIVE");

    public static readonly TransactionStatus Committed = new("COMMITTED");

    public static readonly TransactionStatus Aborted = new("ABORTED");

    public static readonly TransactionStatus CommitInProgress = new("COMMIT_IN_PROGRESS");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onCommitted,
        Func<TResult> onAborted,
        Func<TResult> onCommitInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Committed => onCommitted(),
            _ when this == Aborted => onAborted(),
            _ when this == CommitInProgress => onCommitInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onCommitted,
        Action onAborted,
        Action onCommitInProgress,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Committed) onCommitted();
        else if (this == Aborted) onAborted();
        else if (this == CommitInProgress) onCommitInProgress();
        else otherwise(Value);
    }
}
