using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonLakeFormation.Core.ErrorResponse;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Errors;

public sealed class GetDataLakePrincipalError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private readonly Optional<OperationTimeoutException> _operationTimeoutExceptionValue;

    private GetDataLakePrincipalError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<OperationTimeoutException> operationTimeoutExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _internalServiceExceptionValue = internalServiceExceptionValue;
        _operationTimeoutExceptionValue = operationTimeoutExceptionValue;
    }

    private static GetDataLakePrincipalError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default);

    private static GetDataLakePrincipalError AsInternalServiceException(InternalServiceException value) =>
        new(default, Optional<InternalServiceException>.Some(value), default, default);

    private static GetDataLakePrincipalError AsOperationTimeoutException(OperationTimeoutException value) =>
        new(default, default, Optional<OperationTimeoutException>.Some(value), default);

    private static GetDataLakePrincipalError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value) =>
        _internalServiceExceptionValue.TryGetValue(out value);

    public bool TryGetOperationTimeoutException([NotNullWhen(true)] out OperationTimeoutException? value) =>
        _operationTimeoutExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<InternalServiceException, TResult> onInternalServiceException,
        Func<OperationTimeoutException, TResult> onOperationTimeoutException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetInternalServiceException(out var internalServiceExceptionValue) => onInternalServiceException(
                internalServiceExceptionValue),
            _ when TryGetOperationTimeoutException(
                out var operationTimeoutExceptionValue) => onOperationTimeoutException(operationTimeoutExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetDataLakePrincipalError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<InternalServiceException> onInternalServiceException,
        Action<OperationTimeoutException> onOperationTimeoutException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetInternalServiceException(out var internalServiceExceptionValue)) onInternalServiceException(
            internalServiceExceptionValue);
        else if (TryGetOperationTimeoutException(out var operationTimeoutExceptionValue)) onOperationTimeoutException(
            operationTimeoutExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetDataLakePrincipalError)} holds no value.");
    }

    private static Task<GetDataLakePrincipalError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<OperationTimeoutException>().As(AsOperationTimeoutException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetDataLakePrincipalError> Response { get; } = new(Create);
}
