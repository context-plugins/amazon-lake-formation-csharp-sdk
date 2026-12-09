using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonLakeFormation.Core.ErrorResponse;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Errors;

public sealed class BatchGrantPermissionsError : ApiError
{
    private readonly Optional<InvalidInputException> _invalidInputExceptionValue;

    private BatchGrantPermissionsError(Optional<InvalidInputException> invalidInputExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _invalidInputExceptionValue = invalidInputExceptionValue;
    }

    private static BatchGrantPermissionsError AsInvalidInputException(InvalidInputException value) =>
        new(Optional<InvalidInputException>.Some(value), default);

    private static BatchGrantPermissionsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value) =>
        _invalidInputExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InvalidInputException, TResult> onInvalidInputException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidInputException(out var invalidInputExceptionValue) => onInvalidInputException(
                invalidInputExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(BatchGrantPermissionsError)} holds no value.")
        };

    public void Match(Action<InvalidInputException> onInvalidInputException, Action<RawError> otherwise)
    {
        if (TryGetInvalidInputException(out var invalidInputExceptionValue)) onInvalidInputException(
            invalidInputExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(BatchGrantPermissionsError)} holds no value.");
    }

    private static Task<BatchGrantPermissionsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidInputException>().As(AsInvalidInputException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<BatchGrantPermissionsError> Response { get; } = new(Create);
}
