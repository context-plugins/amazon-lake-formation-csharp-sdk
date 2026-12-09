using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonLakeFormation.Core.ErrorResponse;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Errors;

public sealed class PutDataLakeSettingsError : ApiError
{
    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private readonly Optional<InvalidInputException> _invalidInputExceptionValue;

    private PutDataLakeSettingsError(Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<InvalidInputException> invalidInputExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _internalServiceExceptionValue = internalServiceExceptionValue;
        _invalidInputExceptionValue = invalidInputExceptionValue;
    }

    private static PutDataLakeSettingsError AsInternalServiceException(InternalServiceException value) =>
        new(Optional<InternalServiceException>.Some(value), default, default);

    private static PutDataLakeSettingsError AsInvalidInputException(InvalidInputException value) =>
        new(default, Optional<InvalidInputException>.Some(value), default);

    private static PutDataLakeSettingsError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value) =>
        _internalServiceExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value) =>
        _invalidInputExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InternalServiceException, TResult> onInternalServiceException,
        Func<InvalidInputException, TResult> onInvalidInputException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInternalServiceException(out var internalServiceExceptionValue) => onInternalServiceException(
                internalServiceExceptionValue),
            _ when TryGetInvalidInputException(out var invalidInputExceptionValue) => onInvalidInputException(
                invalidInputExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(PutDataLakeSettingsError)} holds no value.")
        };

    public void Match(Action<InternalServiceException> onInternalServiceException,
        Action<InvalidInputException> onInvalidInputException,
        Action<RawError> otherwise)
    {
        if (TryGetInternalServiceException(out var internalServiceExceptionValue)) onInternalServiceException(
            internalServiceExceptionValue);
        else if (TryGetInvalidInputException(out var invalidInputExceptionValue)) onInvalidInputException(
            invalidInputExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(PutDataLakeSettingsError)} holds no value.");
    }

    private static Task<PutDataLakeSettingsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidInputException>().As(AsInvalidInputException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<PutDataLakeSettingsError> Response { get; } = new(Create);
}
