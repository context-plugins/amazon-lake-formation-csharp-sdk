using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonLakeFormation.Core.ErrorResponse;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Errors;

public sealed class GetWorkUnitsError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<ExpiredException> _expiredExceptionValue;

    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private readonly Optional<InvalidInputException> _invalidInputExceptionValue;

    private readonly Optional<WorkUnitsNotReadyYetException> _workUnitsNotReadyYetExceptionValue;

    private GetWorkUnitsError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<ExpiredException> expiredExceptionValue,
        Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<InvalidInputException> invalidInputExceptionValue,
        Optional<WorkUnitsNotReadyYetException> workUnitsNotReadyYetExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _expiredExceptionValue = expiredExceptionValue;
        _internalServiceExceptionValue = internalServiceExceptionValue;
        _invalidInputExceptionValue = invalidInputExceptionValue;
        _workUnitsNotReadyYetExceptionValue = workUnitsNotReadyYetExceptionValue;
    }

    private static GetWorkUnitsError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default);

    private static GetWorkUnitsError AsExpiredException(ExpiredException value) =>
        new(default, Optional<ExpiredException>.Some(value), default, default, default, default);

    private static GetWorkUnitsError AsInternalServiceException(InternalServiceException value) =>
        new(default, default, Optional<InternalServiceException>.Some(value), default, default, default);

    private static GetWorkUnitsError AsInvalidInputException(InvalidInputException value) =>
        new(default, default, default, Optional<InvalidInputException>.Some(value), default, default);

    private static GetWorkUnitsError AsWorkUnitsNotReadyYetException(WorkUnitsNotReadyYetException value) =>
        new(default, default, default, default, Optional<WorkUnitsNotReadyYetException>.Some(value), default);

    private static GetWorkUnitsError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetExpiredException([NotNullWhen(true)] out ExpiredException? value) =>
        _expiredExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value) =>
        _internalServiceExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value) =>
        _invalidInputExceptionValue.TryGetValue(out value);

    public bool TryGetWorkUnitsNotReadyYetException([NotNullWhen(true)] out WorkUnitsNotReadyYetException? value) =>
        _workUnitsNotReadyYetExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<ExpiredException, TResult> onExpiredException,
        Func<InternalServiceException, TResult> onInternalServiceException,
        Func<InvalidInputException, TResult> onInvalidInputException,
        Func<WorkUnitsNotReadyYetException, TResult> onWorkUnitsNotReadyYetException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetExpiredException(out var expiredExceptionValue) => onExpiredException(expiredExceptionValue),
            _ when TryGetInternalServiceException(out var internalServiceExceptionValue) => onInternalServiceException(
                internalServiceExceptionValue),
            _ when TryGetInvalidInputException(out var invalidInputExceptionValue) => onInvalidInputException(
                invalidInputExceptionValue),
            _ when TryGetWorkUnitsNotReadyYetException(
                out var workUnitsNotReadyYetExceptionValue) => onWorkUnitsNotReadyYetException(
                workUnitsNotReadyYetExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetWorkUnitsError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<ExpiredException> onExpiredException,
        Action<InternalServiceException> onInternalServiceException,
        Action<InvalidInputException> onInvalidInputException,
        Action<WorkUnitsNotReadyYetException> onWorkUnitsNotReadyYetException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetExpiredException(out var expiredExceptionValue)) onExpiredException(expiredExceptionValue);
        else if (TryGetInternalServiceException(out var internalServiceExceptionValue)) onInternalServiceException(
            internalServiceExceptionValue);
        else if (TryGetInvalidInputException(out var invalidInputExceptionValue)) onInvalidInputException(
            invalidInputExceptionValue);
        else if (TryGetWorkUnitsNotReadyYetException(
            out var workUnitsNotReadyYetExceptionValue)) onWorkUnitsNotReadyYetException(
            workUnitsNotReadyYetExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetWorkUnitsError)} holds no value.");
    }

    private static Task<GetWorkUnitsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidInputException>().As(AsInvalidInputException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            410 => response.Json<ExpiredException>().As(AsExpiredException),
            420 => response.Json<WorkUnitsNotReadyYetException>().As(AsWorkUnitsNotReadyYetException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetWorkUnitsError> Response { get; } = new(Create);
}
