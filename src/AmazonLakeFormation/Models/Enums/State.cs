using System;
using System.Text.Json.Serialization;
using AmazonLakeFormation.Core.Enum;

namespace AmazonLakeFormation.Models.Enums;

/// <summary>
/// The state of a query previously submitted. The possible states are: PENDING: the query is pending. WORKUNITS_AVAILABLE: some work units are ready for retrieval and execution. FINISHED: the query planning finished successfully, and all work units are ready for retrieval and execution. ERROR: an error occurred with the query, such as an invalid query ID or a backend error.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed class State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State Pending = new("PENDING");

    public static readonly State WorkunitsAvailable = new("WORKUNITS_AVAILABLE");

    public static readonly State Error = new("ERROR");

    public static readonly State Finished = new("FINISHED");

    public static readonly State Expired = new("EXPIRED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onWorkunitsAvailable,
        Func<TResult> onError,
        Func<TResult> onFinished,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == WorkunitsAvailable => onWorkunitsAvailable(),
            _ when this == Error => onError(),
            _ when this == Finished => onFinished(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onWorkunitsAvailable,
        Action onError,
        Action onFinished,
        Action onExpired,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == WorkunitsAvailable) onWorkunitsAvailable();
        else if (this == Error) onError();
        else if (this == Finished) onFinished();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
