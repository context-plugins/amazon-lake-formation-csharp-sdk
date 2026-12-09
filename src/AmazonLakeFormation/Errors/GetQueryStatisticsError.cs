using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonLakeFormation.Core.ErrorResponse;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Errors;

public sealed class GetQueryStatisticsError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<ExpiredException> _expiredExceptionValue;

    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private readonly Optional<InvalidInputException> _invalidInputExceptionValue;

    private readonly Optional<StatisticsNotReadyYetException> _statisticsNotReadyYetExceptionValue;

    private readonly Optional<ThrottledException> _throttledExceptionValue;

    private GetQueryStatisticsError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<ExpiredException> expiredExceptionValue,
        Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<InvalidInputException> invalidInputExceptionValue,
        Optional<StatisticsNotReadyYetException> statisticsNotReadyYetExceptionValue,
        Optional<ThrottledException> throttledExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _expiredExceptionValue = expiredExceptionValue;
        _internalServiceExceptionValue = internalServiceExceptionValue;
        _invalidInputExceptionValue = invalidInputExceptionValue;
        _statisticsNotReadyYetExceptionValue = statisticsNotReadyYetExceptionValue;
        _throttledExceptionValue = throttledExceptionValue;
    }

    private static GetQueryStatisticsError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default, default);

    private static GetQueryStatisticsError AsExpiredException(ExpiredException value) =>
        new(default, Optional<ExpiredException>.Some(value), default, default, default, default, default);

    private static GetQueryStatisticsError AsInternalServiceException(InternalServiceException value) =>
        new(default, default, Optional<InternalServiceException>.Some(value), default, default, default, default);

    private static GetQueryStatisticsError AsInvalidInputException(InvalidInputException value) =>
        new(default, default, default, Optional<InvalidInputException>.Some(value), default, default, default);

    private static GetQueryStatisticsError AsStatisticsNotReadyYetException(StatisticsNotReadyYetException value) =>
        new(default, default, default, default, Optional<StatisticsNotReadyYetException>.Some(value), default, default);

    private static GetQueryStatisticsError AsThrottledException(ThrottledException value) =>
        new(default, default, default, default, default, Optional<ThrottledException>.Some(value), default);

    private static GetQueryStatisticsError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetExpiredException([NotNullWhen(true)] out ExpiredException? value) =>
        _expiredExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value) =>
        _internalServiceExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value) =>
        _invalidInputExceptionValue.TryGetValue(out value);

    public bool TryGetStatisticsNotReadyYetException([NotNullWhen(true)] out StatisticsNotReadyYetException? value) =>
        _statisticsNotReadyYetExceptionValue.TryGetValue(out value);

    public bool TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value) =>
        _throttledExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<ExpiredException, TResult> onExpiredException,
        Func<InternalServiceException, TResult> onInternalServiceException,
        Func<InvalidInputException, TResult> onInvalidInputException,
        Func<StatisticsNotReadyYetException, TResult> onStatisticsNotReadyYetException,
        Func<ThrottledException, TResult> onThrottledException,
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
            _ when TryGetStatisticsNotReadyYetException(
                out var statisticsNotReadyYetExceptionValue) => onStatisticsNotReadyYetException(
                statisticsNotReadyYetExceptionValue),
            _ when TryGetThrottledException(out var throttledExceptionValue) => onThrottledException(
                throttledExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetQueryStatisticsError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<ExpiredException> onExpiredException,
        Action<InternalServiceException> onInternalServiceException,
        Action<InvalidInputException> onInvalidInputException,
        Action<StatisticsNotReadyYetException> onStatisticsNotReadyYetException,
        Action<ThrottledException> onThrottledException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetExpiredException(out var expiredExceptionValue)) onExpiredException(expiredExceptionValue);
        else if (TryGetInternalServiceException(out var internalServiceExceptionValue)) onInternalServiceException(
            internalServiceExceptionValue);
        else if (TryGetInvalidInputException(out var invalidInputExceptionValue)) onInvalidInputException(
            invalidInputExceptionValue);
        else if (TryGetStatisticsNotReadyYetException(
            out var statisticsNotReadyYetExceptionValue)) onStatisticsNotReadyYetException(
            statisticsNotReadyYetExceptionValue);
        else if (TryGetThrottledException(out var throttledExceptionValue)) onThrottledException(
            throttledExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetQueryStatisticsError)} holds no value.");
    }

    private static Task<GetQueryStatisticsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidInputException>().As(AsInvalidInputException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            410 => response.Json<ExpiredException>().As(AsExpiredException),
            420 => response.Json<StatisticsNotReadyYetException>().As(AsStatisticsNotReadyYetException),
            429 => response.Json<ThrottledException>().As(AsThrottledException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetQueryStatisticsError> Response { get; } = new(Create);
}
