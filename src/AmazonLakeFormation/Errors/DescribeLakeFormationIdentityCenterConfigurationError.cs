using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonLakeFormation.Core.ErrorResponse;
using AmazonLakeFormation.Core.Models;
using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Errors;

public sealed class DescribeLakeFormationIdentityCenterConfigurationError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<EntityNotFoundException> _entityNotFoundExceptionValue;

    private readonly Optional<InternalServiceException> _internalServiceExceptionValue;

    private DescribeLakeFormationIdentityCenterConfigurationError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<EntityNotFoundException> entityNotFoundExceptionValue,
        Optional<InternalServiceException> internalServiceExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _entityNotFoundExceptionValue = entityNotFoundExceptionValue;
        _internalServiceExceptionValue = internalServiceExceptionValue;
    }

    private static DescribeLakeFormationIdentityCenterConfigurationError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default);

    private static DescribeLakeFormationIdentityCenterConfigurationError AsEntityNotFoundException(EntityNotFoundException value) =>
        new(default, Optional<EntityNotFoundException>.Some(value), default, default);

    private static DescribeLakeFormationIdentityCenterConfigurationError AsInternalServiceException(InternalServiceException value) =>
        new(default, default, Optional<InternalServiceException>.Some(value), default);

    private static DescribeLakeFormationIdentityCenterConfigurationError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value) =>
        _entityNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value) =>
        _internalServiceExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<EntityNotFoundException, TResult> onEntityNotFoundException,
        Func<InternalServiceException, TResult> onInternalServiceException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetEntityNotFoundException(out var entityNotFoundExceptionValue) => onEntityNotFoundException(
                entityNotFoundExceptionValue),
            _ when TryGetInternalServiceException(out var internalServiceExceptionValue) => onInternalServiceException(
                internalServiceExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(DescribeLakeFormationIdentityCenterConfigurationError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<EntityNotFoundException> onEntityNotFoundException,
        Action<InternalServiceException> onInternalServiceException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetEntityNotFoundException(out var entityNotFoundExceptionValue)) onEntityNotFoundException(
            entityNotFoundExceptionValue);
        else if (TryGetInternalServiceException(out var internalServiceExceptionValue)) onInternalServiceException(
            internalServiceExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(DescribeLakeFormationIdentityCenterConfigurationError)} holds no value.");
    }

    private static Task<DescribeLakeFormationIdentityCenterConfigurationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<EntityNotFoundException>().As(AsEntityNotFoundException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            500 => response.Json<InternalServiceException>().As(AsInternalServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DescribeLakeFormationIdentityCenterConfigurationError> Response { get; } = new(
        Create);
}
