using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonLakeFormation.Core.ErrorResponse;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Errors;

public sealed class DeleteObjectsOnCancelError : ApiError
{
    private readonly Optional<ConcurrentModificationException> _concurrentModificationExceptionValue;

    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private DeleteObjectsOnCancelError(Optional<ConcurrentModificationException> concurrentModificationExceptionValue,
        Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _concurrentModificationExceptionValue = concurrentModificationExceptionValue;
        _internalServiceExceptionValue = internalServiceExceptionValue;
    }

    private static DeleteObjectsOnCancelError AsConcurrentModificationException(ConcurrentModificationException value) =>
        new(Optional<ConcurrentModificationException>.Some(value), default, default);

    private static DeleteObjectsOnCancelError AsInternalServiceException(InternalServiceException value) =>
        new(default, Optional<InternalServiceException>.Some(value), default);

    private static DeleteObjectsOnCancelError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value) =>
        _concurrentModificationExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value) =>
        _internalServiceExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ConcurrentModificationException, TResult> onConcurrentModificationException,
        Func<InternalServiceException, TResult> onInternalServiceException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetConcurrentModificationException(
                out var concurrentModificationExceptionValue) => onConcurrentModificationException(
                concurrentModificationExceptionValue),
            _ when TryGetInternalServiceException(out var internalServiceExceptionValue) => onInternalServiceException(
                internalServiceExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteObjectsOnCancelError)} holds no value.")
        };

    public void Match(Action<ConcurrentModificationException> onConcurrentModificationException,
        Action<InternalServiceException> onInternalServiceException,
        Action<RawError> otherwise)
    {
        if (TryGetConcurrentModificationException(
            out var concurrentModificationExceptionValue)) onConcurrentModificationException(
            concurrentModificationExceptionValue);
        else if (TryGetInternalServiceException(out var internalServiceExceptionValue)) onInternalServiceException(
            internalServiceExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteObjectsOnCancelError)} holds no value.");
    }

    private static Task<DeleteObjectsOnCancelError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ConcurrentModificationException>().As(AsConcurrentModificationException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteObjectsOnCancelError> Response { get; } = new(Create);
}
