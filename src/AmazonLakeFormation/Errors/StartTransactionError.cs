using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonLakeFormation.Core.ErrorResponse;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Errors;

public sealed class StartTransactionError : ApiError
{
    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private readonly Optional<OperationTimeoutException> _operationTimeoutExceptionValue;

    private StartTransactionError(Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<OperationTimeoutException> operationTimeoutExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _internalServiceExceptionValue = internalServiceExceptionValue;
        _operationTimeoutExceptionValue = operationTimeoutExceptionValue;
    }

    private static StartTransactionError AsInternalServiceException(InternalServiceException value) =>
        new(Optional<InternalServiceException>.Some(value), default, default);

    private static StartTransactionError AsOperationTimeoutException(OperationTimeoutException value) =>
        new(default, Optional<OperationTimeoutException>.Some(value), default);

    private static StartTransactionError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value) =>
        _internalServiceExceptionValue.TryGetValue(out value);

    public bool TryGetOperationTimeoutException([NotNullWhen(true)] out OperationTimeoutException? value) =>
        _operationTimeoutExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InternalServiceException, TResult> onInternalServiceException,
        Func<OperationTimeoutException, TResult> onOperationTimeoutException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInternalServiceException(out var internalServiceExceptionValue) => onInternalServiceException(
                internalServiceExceptionValue),
            _ when TryGetOperationTimeoutException(
                out var operationTimeoutExceptionValue) => onOperationTimeoutException(operationTimeoutExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(StartTransactionError)} holds no value.")
        };

    public void Match(Action<InternalServiceException> onInternalServiceException,
        Action<OperationTimeoutException> onOperationTimeoutException,
        Action<RawError> otherwise)
    {
        if (TryGetInternalServiceException(out var internalServiceExceptionValue)) onInternalServiceException(
            internalServiceExceptionValue);
        else if (TryGetOperationTimeoutException(out var operationTimeoutExceptionValue)) onOperationTimeoutException(
            operationTimeoutExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(StartTransactionError)} holds no value.");
    }

    private static Task<StartTransactionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<OperationTimeoutException>().As(AsOperationTimeoutException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<StartTransactionError> Response { get; } = new(Create);
}
