using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonLakeFormation.Core.ErrorResponse;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Errors;

public sealed class GetDataLakeSettingsError : ApiError
{
    private readonly Optional<EntityNotFoundException> _entityNotFoundExceptionValue;

    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private GetDataLakeSettingsError(Optional<EntityNotFoundException> entityNotFoundExceptionValue,
        Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _entityNotFoundExceptionValue = entityNotFoundExceptionValue;
        _internalServiceExceptionValue = internalServiceExceptionValue;
    }

    private static GetDataLakeSettingsError AsEntityNotFoundException(EntityNotFoundException value) =>
        new(Optional<EntityNotFoundException>.Some(value), default, default);

    private static GetDataLakeSettingsError AsInternalServiceException(InternalServiceException value) =>
        new(default, Optional<InternalServiceException>.Some(value), default);

    private static GetDataLakeSettingsError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value) =>
        _entityNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value) =>
        _internalServiceExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<EntityNotFoundException, TResult> onEntityNotFoundException,
        Func<InternalServiceException, TResult> onInternalServiceException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetEntityNotFoundException(out var entityNotFoundExceptionValue) => onEntityNotFoundException(
                entityNotFoundExceptionValue),
            _ when TryGetInternalServiceException(out var internalServiceExceptionValue) => onInternalServiceException(
                internalServiceExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetDataLakeSettingsError)} holds no value.")
        };

    public void Match(Action<EntityNotFoundException> onEntityNotFoundException,
        Action<InternalServiceException> onInternalServiceException,
        Action<RawError> otherwise)
    {
        if (TryGetEntityNotFoundException(out var entityNotFoundExceptionValue)) onEntityNotFoundException(
            entityNotFoundExceptionValue);
        else if (TryGetInternalServiceException(out var internalServiceExceptionValue)) onInternalServiceException(
            internalServiceExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetDataLakeSettingsError)} holds no value.");
    }

    private static Task<GetDataLakeSettingsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<EntityNotFoundException>().As(AsEntityNotFoundException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetDataLakeSettingsError> Response { get; } = new(Create);
}
