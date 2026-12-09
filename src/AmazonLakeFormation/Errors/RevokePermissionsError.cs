using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonLakeFormation.Core.ErrorResponse;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Errors;

public sealed class RevokePermissionsError : ApiError
{
    private readonly Optional<ConcurrentModificationException> _concurrentModificationExceptionValue;

    private RevokePermissionsError(Optional<ConcurrentModificationException> concurrentModificationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _concurrentModificationExceptionValue = concurrentModificationExceptionValue;
    }

    private static RevokePermissionsError AsConcurrentModificationException(ConcurrentModificationException value) =>
        new(Optional<ConcurrentModificationException>.Some(value), default);

    private static RevokePermissionsError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value) =>
        _concurrentModificationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ConcurrentModificationException, TResult> onConcurrentModificationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetConcurrentModificationException(
                out var concurrentModificationExceptionValue) => onConcurrentModificationException(
                concurrentModificationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RevokePermissionsError)} holds no value.")
        };

    public void Match(Action<ConcurrentModificationException> onConcurrentModificationException,
        Action<RawError> otherwise)
    {
        if (TryGetConcurrentModificationException(
            out var concurrentModificationExceptionValue)) onConcurrentModificationException(
            concurrentModificationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RevokePermissionsError)} holds no value.");
    }

    private static Task<RevokePermissionsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ConcurrentModificationException>().As(AsConcurrentModificationException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RevokePermissionsError> Response { get; } = new(Create);
}
