using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonLakeFormation.Core.ErrorResponse;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Errors;

public sealed class BatchRevokePermissionsError : ApiError
{
    private readonly Optional<InvalidInputException> _invalidInputExceptionValue;

    private BatchRevokePermissionsError(Optional<InvalidInputException> invalidInputExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _invalidInputExceptionValue = invalidInputExceptionValue;
    }

    private static BatchRevokePermissionsError AsInvalidInputException(InvalidInputException value) =>
        new(Optional<InvalidInputException>.Some(value), default);

    private static BatchRevokePermissionsError AsFallback(RawError value) =>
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
            _ => throw new InvalidOperationException($"{nameof(BatchRevokePermissionsError)} holds no value.")
        };

    public void Match(Action<InvalidInputException> onInvalidInputException, Action<RawError> otherwise)
    {
        if (TryGetInvalidInputException(out var invalidInputExceptionValue)) onInvalidInputException(
            invalidInputExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(BatchRevokePermissionsError)} holds no value.");
    }

    private static Task<BatchRevokePermissionsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidInputException>().As(AsInvalidInputException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<BatchRevokePermissionsError> Response { get; } = new(Create);
}
