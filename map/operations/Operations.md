<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonLakeFormation/Api/Operations.cs` · 64 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddLfTagsToResource

- **Auth**: `options.Sigv4`
- **Signature**: `AddLfTagsToResource(AddLfTagsToResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AddLfTagsToResourceResponse`
- **Result**: `Task<ApiResult<AddLfTagsToResourceResponse, AddLfTagsToResourceError>> AddLfTagsToResourceAsResult(AddLfTagsToResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddLfTagsToResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddLfTagsToResourceOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/AddLfTagsToResourceOperationRequest.cs` |
| `AddLfTagsToResourceRequest` | `src/AmazonLakeFormation/Models/AddLfTagsToResourceRequest.cs` |
| `AddLfTagsToResourceResponse` | `src/AmazonLakeFormation/Models/AddLfTagsToResourceResponse.cs` |
| `AddLfTagsToResourceError` | `src/AmazonLakeFormation/Errors/AddLfTagsToResourceError.cs` |
| `ConcurrentModificationException` | `src/AmazonLakeFormation/Models/ConcurrentModificationException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### AssumeDecoratedRoleWithSaml

- **Auth**: `options.Sigv4`
- **Signature**: `AssumeDecoratedRoleWithSaml(AssumeDecoratedRoleWithSamlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AssumeDecoratedRoleWithSamlResponse`
- **Result**: `Task<ApiResult<AssumeDecoratedRoleWithSamlResponse, AssumeDecoratedRoleWithSamlError>> AssumeDecoratedRoleWithSamlAsResult(AssumeDecoratedRoleWithSamlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssumeDecoratedRoleWithSamlError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssumeDecoratedRoleWithSamlOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/AssumeDecoratedRoleWithSamlOperationRequest.cs` |
| `AssumeDecoratedRoleWithSamlRequest` | `src/AmazonLakeFormation/Models/AssumeDecoratedRoleWithSamlRequest.cs` |
| `AssumeDecoratedRoleWithSamlResponse` | `src/AmazonLakeFormation/Models/AssumeDecoratedRoleWithSamlResponse.cs` |
| `AssumeDecoratedRoleWithSamlError` | `src/AmazonLakeFormation/Errors/AssumeDecoratedRoleWithSamlError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### AttachRlsPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `AttachRlsPolicy(AttachRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AttachRlsPolicyError>> AttachRlsPolicyAsResult(AttachRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AttachRlsPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetAlreadyExistsException([NotNullWhen(true)] out AlreadyExistsException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachRlsPolicyOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/AttachRlsPolicyOperationRequest.cs` |
| `AttachRlsPolicyRequest` | `src/AmazonLakeFormation/Models/AttachRlsPolicyRequest.cs` |
| `AttachRlsPolicyError` | `src/AmazonLakeFormation/Errors/AttachRlsPolicyError.cs` |
| `AlreadyExistsException` | `src/AmazonLakeFormation/Models/AlreadyExistsException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### BatchGrantPermissions

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGrantPermissions(BatchGrantPermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGrantPermissionsResponse`
- **Result**: `Task<ApiResult<BatchGrantPermissionsResponse, BatchGrantPermissionsError>> BatchGrantPermissionsAsResult(BatchGrantPermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGrantPermissionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGrantPermissionsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/BatchGrantPermissionsOperationRequest.cs` |
| `BatchGrantPermissionsRequest` | `src/AmazonLakeFormation/Models/BatchGrantPermissionsRequest.cs` |
| `BatchGrantPermissionsResponse` | `src/AmazonLakeFormation/Models/BatchGrantPermissionsResponse.cs` |
| `BatchGrantPermissionsError` | `src/AmazonLakeFormation/Errors/BatchGrantPermissionsError.cs` |
| `InvalidInputException` | `src/AmazonLakeFormation/Models/InvalidInputException.cs` |

### BatchRevokePermissions

- **Auth**: `options.Sigv4`
- **Signature**: `BatchRevokePermissions(BatchRevokePermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchRevokePermissionsResponse`
- **Result**: `Task<ApiResult<BatchRevokePermissionsResponse, BatchRevokePermissionsError>> BatchRevokePermissionsAsResult(BatchRevokePermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchRevokePermissionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchRevokePermissionsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/BatchRevokePermissionsOperationRequest.cs` |
| `BatchRevokePermissionsRequest` | `src/AmazonLakeFormation/Models/BatchRevokePermissionsRequest.cs` |
| `BatchRevokePermissionsResponse` | `src/AmazonLakeFormation/Models/BatchRevokePermissionsResponse.cs` |
| `BatchRevokePermissionsError` | `src/AmazonLakeFormation/Errors/BatchRevokePermissionsError.cs` |
| `InvalidInputException` | `src/AmazonLakeFormation/Models/InvalidInputException.cs` |

### CancelTransaction

- **Auth**: `options.Sigv4`
- **Signature**: `CancelTransaction(CancelTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CancelTransactionError>> CancelTransactionAsResult(CancelTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelTransactionError>` — **Case A (typed)**
- **Error accessors**: `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [400] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelTransactionOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/CancelTransactionOperationRequest.cs` |
| `CancelTransactionRequest` | `src/AmazonLakeFormation/Models/CancelTransactionRequest.cs` |
| `CancelTransactionError` | `src/AmazonLakeFormation/Errors/CancelTransactionError.cs` |
| `ConcurrentModificationException` | `src/AmazonLakeFormation/Models/ConcurrentModificationException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### CommitTransaction

- **Auth**: `options.Sigv4`
- **Signature**: `CommitTransaction(CommitTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CommitTransactionResponse`
- **Result**: `Task<ApiResult<CommitTransactionResponse, CommitTransactionError>> CommitTransactionAsResult(CommitTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CommitTransactionError>` — **Case A (typed)**
- **Error accessors**: `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [400] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CommitTransactionOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/CommitTransactionOperationRequest.cs` |
| `CommitTransactionRequest` | `src/AmazonLakeFormation/Models/CommitTransactionRequest.cs` |
| `CommitTransactionResponse` | `src/AmazonLakeFormation/Models/CommitTransactionResponse.cs` |
| `CommitTransactionError` | `src/AmazonLakeFormation/Errors/CommitTransactionError.cs` |
| `ConcurrentModificationException` | `src/AmazonLakeFormation/Models/ConcurrentModificationException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### CreateDataCellsFilter

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDataCellsFilter(CreateDataCellsFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CreateDataCellsFilterError>> CreateDataCellsFilterAsResult(CreateDataCellsFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDataCellsFilterError>` — **Case A (typed)**
- **Error accessors**: `TryGetAlreadyExistsException([NotNullWhen(true)] out AlreadyExistsException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDataCellsFilterOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/CreateDataCellsFilterOperationRequest.cs` |
| `CreateDataCellsFilterRequest` | `src/AmazonLakeFormation/Models/CreateDataCellsFilterRequest.cs` |
| `CreateDataCellsFilterError` | `src/AmazonLakeFormation/Errors/CreateDataCellsFilterError.cs` |
| `AlreadyExistsException` | `src/AmazonLakeFormation/Models/AlreadyExistsException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### CreateLakeFormationIdentityCenterConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLakeFormationIdentityCenterConfiguration(CreateLakeFormationIdentityCenterConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateLakeFormationIdentityCenterConfigurationResponse`
- **Result**: `Task<ApiResult<CreateLakeFormationIdentityCenterConfigurationResponse, CreateLakeFormationIdentityCenterConfigurationError>> CreateLakeFormationIdentityCenterConfigurationAsResult(CreateLakeFormationIdentityCenterConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLakeFormationIdentityCenterConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAlreadyExistsException([NotNullWhen(true)] out AlreadyExistsException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLakeFormationIdentityCenterConfigurationOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/CreateLakeFormationIdentityCenterConfigurationOperationRequest.cs` |
| `CreateLakeFormationIdentityCenterConfigurationRequest` | `src/AmazonLakeFormation/Models/CreateLakeFormationIdentityCenterConfigurationRequest.cs` |
| `CreateLakeFormationIdentityCenterConfigurationResponse` | `src/AmazonLakeFormation/Models/CreateLakeFormationIdentityCenterConfigurationResponse.cs` |
| `CreateLakeFormationIdentityCenterConfigurationError` | `src/AmazonLakeFormation/Errors/CreateLakeFormationIdentityCenterConfigurationError.cs` |
| `AlreadyExistsException` | `src/AmazonLakeFormation/Models/AlreadyExistsException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### CreateLakeFormationOptIn

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLakeFormationOptIn(CreateLakeFormationOptInOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CreateLakeFormationOptInError>> CreateLakeFormationOptInAsResult(CreateLakeFormationOptInOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLakeFormationOptInError>` — **Case A (typed)**
- **Error accessors**: `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLakeFormationOptInOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/CreateLakeFormationOptInOperationRequest.cs` |
| `CreateLakeFormationOptInRequest` | `src/AmazonLakeFormation/Models/CreateLakeFormationOptInRequest.cs` |
| `CreateLakeFormationOptInError` | `src/AmazonLakeFormation/Errors/CreateLakeFormationOptInError.cs` |
| `ConcurrentModificationException` | `src/AmazonLakeFormation/Models/ConcurrentModificationException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### CreateLfTag

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLfTag(CreateLfTagRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CreateLfTagError>> CreateLfTagAsResult(CreateLfTagRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLfTagError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLfTagRequest` | `src/AmazonLakeFormation/Requests/Operations/CreateLfTagRequest.cs` |
| `LfTagKeyResource` | `src/AmazonLakeFormation/Models/LfTagKeyResource.cs` |
| `CreateLfTagError` | `src/AmazonLakeFormation/Errors/CreateLfTagError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### CreateLfTagExpression

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLfTagExpression(CreateLfTagExpressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CreateLfTagExpressionError>> CreateLfTagExpressionAsResult(CreateLfTagExpressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLfTagExpressionError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLfTagExpressionOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/CreateLfTagExpressionOperationRequest.cs` |
| `CreateLfTagExpressionRequest` | `src/AmazonLakeFormation/Models/CreateLfTagExpressionRequest.cs` |
| `CreateLfTagExpressionError` | `src/AmazonLakeFormation/Errors/CreateLfTagExpressionError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### CreateRlsPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRlsPolicy(CreateRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CreateRlsPolicyError>> CreateRlsPolicyAsResult(CreateRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateRlsPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetAlreadyExistsException([NotNullWhen(true)] out AlreadyExistsException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRlsPolicyOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/CreateRlsPolicyOperationRequest.cs` |
| `CreateRlsPolicyRequest` | `src/AmazonLakeFormation/Models/CreateRlsPolicyRequest.cs` |
| `CreateRlsPolicyError` | `src/AmazonLakeFormation/Errors/CreateRlsPolicyError.cs` |
| `AlreadyExistsException` | `src/AmazonLakeFormation/Models/AlreadyExistsException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### DeleteDataCellsFilter

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDataCellsFilter(DeleteDataCellsFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteDataCellsFilterError>> DeleteDataCellsFilterAsResult(DeleteDataCellsFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDataCellsFilterError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDataCellsFilterOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/DeleteDataCellsFilterOperationRequest.cs` |
| `DeleteDataCellsFilterRequest` | `src/AmazonLakeFormation/Models/DeleteDataCellsFilterRequest.cs` |
| `DeleteDataCellsFilterError` | `src/AmazonLakeFormation/Errors/DeleteDataCellsFilterError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### DeleteLakeFormationIdentityCenterConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLakeFormationIdentityCenterConfiguration(DeleteLakeFormationIdentityCenterConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteLakeFormationIdentityCenterConfigurationError>> DeleteLakeFormationIdentityCenterConfigurationAsResult(DeleteLakeFormationIdentityCenterConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLakeFormationIdentityCenterConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLakeFormationIdentityCenterConfigurationOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/DeleteLakeFormationIdentityCenterConfigurationOperationRequest.cs` |
| `DeleteLakeFormationIdentityCenterConfigurationRequest` | `src/AmazonLakeFormation/Models/DeleteLakeFormationIdentityCenterConfigurationRequest.cs` |
| `DeleteLakeFormationIdentityCenterConfigurationError` | `src/AmazonLakeFormation/Errors/DeleteLakeFormationIdentityCenterConfigurationError.cs` |
| `ConcurrentModificationException` | `src/AmazonLakeFormation/Models/ConcurrentModificationException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### DeleteLakeFormationOptIn

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLakeFormationOptIn(DeleteLakeFormationOptInOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteLakeFormationOptInError>> DeleteLakeFormationOptInAsResult(DeleteLakeFormationOptInOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLakeFormationOptInError>` — **Case A (typed)**
- **Error accessors**: `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLakeFormationOptInOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/DeleteLakeFormationOptInOperationRequest.cs` |
| `DeleteLakeFormationOptInRequest` | `src/AmazonLakeFormation/Models/DeleteLakeFormationOptInRequest.cs` |
| `DeleteLakeFormationOptInError` | `src/AmazonLakeFormation/Errors/DeleteLakeFormationOptInError.cs` |
| `ConcurrentModificationException` | `src/AmazonLakeFormation/Models/ConcurrentModificationException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### DeleteLfTag

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLfTag(DeleteLfTagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteLfTagError>> DeleteLfTagAsResult(DeleteLfTagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLfTagError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLfTagOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/DeleteLfTagOperationRequest.cs` |
| `DeleteLfTagRequest` | `src/AmazonLakeFormation/Models/DeleteLfTagRequest.cs` |
| `DeleteLfTagError` | `src/AmazonLakeFormation/Errors/DeleteLfTagError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### DeleteLfTagExpression

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLfTagExpression(DeleteLfTagExpressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteLfTagExpressionError>> DeleteLfTagExpressionAsResult(DeleteLfTagExpressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLfTagExpressionError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLfTagExpressionOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/DeleteLfTagExpressionOperationRequest.cs` |
| `DeleteLfTagExpressionRequest` | `src/AmazonLakeFormation/Models/DeleteLfTagExpressionRequest.cs` |
| `DeleteLfTagExpressionError` | `src/AmazonLakeFormation/Errors/DeleteLfTagExpressionError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### DeleteObjectsOnCancel

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteObjectsOnCancel(DeleteObjectsOnCancelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteObjectsOnCancelError>> DeleteObjectsOnCancelAsResult(DeleteObjectsOnCancelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteObjectsOnCancelError>` — **Case A (typed)**
- **Error accessors**: `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [400] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteObjectsOnCancelOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/DeleteObjectsOnCancelOperationRequest.cs` |
| `DeleteObjectsOnCancelRequest` | `src/AmazonLakeFormation/Models/DeleteObjectsOnCancelRequest.cs` |
| `DeleteObjectsOnCancelError` | `src/AmazonLakeFormation/Errors/DeleteObjectsOnCancelError.cs` |
| `ConcurrentModificationException` | `src/AmazonLakeFormation/Models/ConcurrentModificationException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### DeleteRlsPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRlsPolicy(DeleteRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteRlsPolicyError>> DeleteRlsPolicyAsResult(DeleteRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRlsPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRlsPolicyOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/DeleteRlsPolicyOperationRequest.cs` |
| `DeleteRlsPolicyRequest` | `src/AmazonLakeFormation/Models/DeleteRlsPolicyRequest.cs` |
| `DeleteRlsPolicyError` | `src/AmazonLakeFormation/Errors/DeleteRlsPolicyError.cs` |
| `ConcurrentModificationException` | `src/AmazonLakeFormation/Models/ConcurrentModificationException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### DescribeLakeFormationIdentityCenterConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLakeFormationIdentityCenterConfiguration(DescribeLakeFormationIdentityCenterConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeLakeFormationIdentityCenterConfigurationResponse`
- **Result**: `Task<ApiResult<DescribeLakeFormationIdentityCenterConfigurationResponse, DescribeLakeFormationIdentityCenterConfigurationError>> DescribeLakeFormationIdentityCenterConfigurationAsResult(DescribeLakeFormationIdentityCenterConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeLakeFormationIdentityCenterConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLakeFormationIdentityCenterConfigurationOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/DescribeLakeFormationIdentityCenterConfigurationOperationRequest.cs` |
| `DescribeLakeFormationIdentityCenterConfigurationRequest` | `src/AmazonLakeFormation/Models/DescribeLakeFormationIdentityCenterConfigurationRequest.cs` |
| `DescribeLakeFormationIdentityCenterConfigurationResponse` | `src/AmazonLakeFormation/Models/DescribeLakeFormationIdentityCenterConfigurationResponse.cs` |
| `DescribeLakeFormationIdentityCenterConfigurationError` | `src/AmazonLakeFormation/Errors/DescribeLakeFormationIdentityCenterConfigurationError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### DescribeTransaction

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTransaction(DescribeTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeTransactionResponse`
- **Result**: `Task<ApiResult<DescribeTransactionResponse, DescribeTransactionError>> DescribeTransactionAsResult(DescribeTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeTransactionError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTransactionOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/DescribeTransactionOperationRequest.cs` |
| `DescribeTransactionRequest` | `src/AmazonLakeFormation/Models/DescribeTransactionRequest.cs` |
| `DescribeTransactionResponse` | `src/AmazonLakeFormation/Models/DescribeTransactionResponse.cs` |
| `DescribeTransactionError` | `src/AmazonLakeFormation/Errors/DescribeTransactionError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### DetachRlsPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DetachRlsPolicy(DetachRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DetachRlsPolicyError>> DetachRlsPolicyAsResult(DetachRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DetachRlsPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachRlsPolicyOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/DetachRlsPolicyOperationRequest.cs` |
| `DetachRlsPolicyRequest` | `src/AmazonLakeFormation/Models/DetachRlsPolicyRequest.cs` |
| `DetachRlsPolicyError` | `src/AmazonLakeFormation/Errors/DetachRlsPolicyError.cs` |
| `ConcurrentModificationException` | `src/AmazonLakeFormation/Models/ConcurrentModificationException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### ExtendTransaction

- **Auth**: `options.Sigv4`
- **Signature**: `ExtendTransaction(ExtendTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, ExtendTransactionError>> ExtendTransactionAsResult(ExtendTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ExtendTransactionError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExtendTransactionOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/ExtendTransactionOperationRequest.cs` |
| `ExtendTransactionRequest` | `src/AmazonLakeFormation/Models/ExtendTransactionRequest.cs` |
| `ExtendTransactionError` | `src/AmazonLakeFormation/Errors/ExtendTransactionError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### GetDataCellsFilter

- **Auth**: `options.Sigv4`
- **Signature**: `GetDataCellsFilter(GetDataCellsFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetDataCellsFilterResponse`
- **Result**: `Task<ApiResult<GetDataCellsFilterResponse, GetDataCellsFilterError>> GetDataCellsFilterAsResult(GetDataCellsFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDataCellsFilterError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataCellsFilterOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/GetDataCellsFilterOperationRequest.cs` |
| `GetDataCellsFilterRequest` | `src/AmazonLakeFormation/Models/GetDataCellsFilterRequest.cs` |
| `GetDataCellsFilterResponse` | `src/AmazonLakeFormation/Models/GetDataCellsFilterResponse.cs` |
| `GetDataCellsFilterError` | `src/AmazonLakeFormation/Errors/GetDataCellsFilterError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### GetDataLakePrincipal

- **Auth**: `options.Sigv4`
- **Signature**: `GetDataLakePrincipal(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetDataLakePrincipalResponse`
- **Result**: `Task<ApiResult<GetDataLakePrincipalResponse, GetDataLakePrincipalError>> GetDataLakePrincipalAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDataLakePrincipalError>` — **Case A (typed)**
- **Error accessors**: `TryGetOperationTimeoutException([NotNullWhen(true)] out OperationTimeoutException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataLakePrincipalResponse` | `src/AmazonLakeFormation/Models/GetDataLakePrincipalResponse.cs` |
| `GetDataLakePrincipalError` | `src/AmazonLakeFormation/Errors/GetDataLakePrincipalError.cs` |
| `OperationTimeoutException` | `src/AmazonLakeFormation/Models/OperationTimeoutException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### GetDataLakeSettings

- **Auth**: `options.Sigv4`
- **Signature**: `GetDataLakeSettings(GetDataLakeSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetDataLakeSettingsResponse`
- **Result**: `Task<ApiResult<GetDataLakeSettingsResponse, GetDataLakeSettingsError>> GetDataLakeSettingsAsResult(GetDataLakeSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDataLakeSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataLakeSettingsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/GetDataLakeSettingsOperationRequest.cs` |
| `GetDataLakeSettingsRequest` | `src/AmazonLakeFormation/Models/GetDataLakeSettingsRequest.cs` |
| `GetDataLakeSettingsResponse` | `src/AmazonLakeFormation/Models/GetDataLakeSettingsResponse.cs` |
| `GetDataLakeSettingsError` | `src/AmazonLakeFormation/Errors/GetDataLakeSettingsError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### GetEffectivePermissionsForPath

- **Auth**: `options.Sigv4`
- **Signature**: `GetEffectivePermissionsForPath(GetEffectivePermissionsForPathOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetEffectivePermissionsForPathResponse`
- **Result**: `Task<ApiResult<GetEffectivePermissionsForPathResponse, GetEffectivePermissionsForPathError>> GetEffectivePermissionsForPathAsResult(GetEffectivePermissionsForPathOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEffectivePermissionsForPathError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEffectivePermissionsForPathOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/GetEffectivePermissionsForPathOperationRequest.cs` |
| `GetEffectivePermissionsForPathRequest` | `src/AmazonLakeFormation/Models/GetEffectivePermissionsForPathRequest.cs` |
| `GetEffectivePermissionsForPathResponse` | `src/AmazonLakeFormation/Models/GetEffectivePermissionsForPathResponse.cs` |
| `GetEffectivePermissionsForPathError` | `src/AmazonLakeFormation/Errors/GetEffectivePermissionsForPathError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### GetGlueFunctionSessionContext

- **Auth**: `options.Sigv4`
- **Signature**: `GetGlueFunctionSessionContext(GetGlueFunctionSessionContextOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetGlueFunctionSessionContextResponse`
- **Result**: `Task<ApiResult<GetGlueFunctionSessionContextResponse, GetGlueFunctionSessionContextError>> GetGlueFunctionSessionContextAsResult(GetGlueFunctionSessionContextOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetGlueFunctionSessionContextError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGlueFunctionSessionContextOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/GetGlueFunctionSessionContextOperationRequest.cs` |
| `GetGlueFunctionSessionContextRequest` | `src/AmazonLakeFormation/Models/GetGlueFunctionSessionContextRequest.cs` |
| `GetGlueFunctionSessionContextResponse` | `src/AmazonLakeFormation/Models/GetGlueFunctionSessionContextResponse.cs` |
| `GetGlueFunctionSessionContextError` | `src/AmazonLakeFormation/Errors/GetGlueFunctionSessionContextError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### GetLfTag

- **Auth**: `options.Sigv4`
- **Signature**: `GetLfTag(GetLfTagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetLfTagResponse`
- **Result**: `Task<ApiResult<GetLfTagResponse, GetLfTagError>> GetLfTagAsResult(GetLfTagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLfTagError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLfTagOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/GetLfTagOperationRequest.cs` |
| `GetLfTagRequest` | `src/AmazonLakeFormation/Models/GetLfTagRequest.cs` |
| `GetLfTagResponse` | `src/AmazonLakeFormation/Models/GetLfTagResponse.cs` |
| `GetLfTagError` | `src/AmazonLakeFormation/Errors/GetLfTagError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### GetLfTagExpression

- **Auth**: `options.Sigv4`
- **Signature**: `GetLfTagExpression(GetLfTagExpressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetLfTagExpressionResponse`
- **Result**: `Task<ApiResult<GetLfTagExpressionResponse, GetLfTagExpressionError>> GetLfTagExpressionAsResult(GetLfTagExpressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLfTagExpressionError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLfTagExpressionOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/GetLfTagExpressionOperationRequest.cs` |
| `GetLfTagExpressionRequest` | `src/AmazonLakeFormation/Models/GetLfTagExpressionRequest.cs` |
| `GetLfTagExpressionResponse` | `src/AmazonLakeFormation/Models/GetLfTagExpressionResponse.cs` |
| `GetLfTagExpressionError` | `src/AmazonLakeFormation/Errors/GetLfTagExpressionError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### GetQueryState

- **Auth**: `options.Sigv4`
- **Signature**: `GetQueryState(GetQueryStateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetQueryStateResponse`
- **Result**: `Task<ApiResult<GetQueryStateResponse, GetQueryStateError>> GetQueryStateAsResult(GetQueryStateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetQueryStateError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetQueryStateOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/GetQueryStateOperationRequest.cs` |
| `GetQueryStateRequest` | `src/AmazonLakeFormation/Models/GetQueryStateRequest.cs` |
| `GetQueryStateResponse` | `src/AmazonLakeFormation/Models/GetQueryStateResponse.cs` |
| `GetQueryStateError` | `src/AmazonLakeFormation/Errors/GetQueryStateError.cs` |
| `InvalidInputException` | `src/AmazonLakeFormation/Models/InvalidInputException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### GetQueryStatistics

- **Auth**: `options.Sigv4`
- **Signature**: `GetQueryStatistics(GetQueryStatisticsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetQueryStatisticsResponse`
- **Result**: `Task<ApiResult<GetQueryStatisticsResponse, GetQueryStatisticsError>> GetQueryStatisticsAsResult(GetQueryStatisticsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetQueryStatisticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetExpiredException([NotNullWhen(true)] out ExpiredException? value)` [410] · `TryGetStatisticsNotReadyYetException([NotNullWhen(true)] out StatisticsNotReadyYetException? value)` [420] · `TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetQueryStatisticsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/GetQueryStatisticsOperationRequest.cs` |
| `GetQueryStatisticsRequest` | `src/AmazonLakeFormation/Models/GetQueryStatisticsRequest.cs` |
| `GetQueryStatisticsResponse` | `src/AmazonLakeFormation/Models/GetQueryStatisticsResponse.cs` |
| `GetQueryStatisticsError` | `src/AmazonLakeFormation/Errors/GetQueryStatisticsError.cs` |
| `InvalidInputException` | `src/AmazonLakeFormation/Models/InvalidInputException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `ExpiredException` | `src/AmazonLakeFormation/Models/ExpiredException.cs` |
| `StatisticsNotReadyYetException` | `src/AmazonLakeFormation/Models/StatisticsNotReadyYetException.cs` |
| `ThrottledException` | `src/AmazonLakeFormation/Models/ThrottledException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### GetResourceLfTags

- **Auth**: `options.Sigv4`
- **Signature**: `GetResourceLfTags(GetResourceLfTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetResourceLfTagsResponse`
- **Result**: `Task<ApiResult<GetResourceLfTagsResponse, GetResourceLfTagsError>> GetResourceLfTagsAsResult(GetResourceLfTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetResourceLfTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourceLfTagsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/GetResourceLfTagsOperationRequest.cs` |
| `GetResourceLfTagsRequest` | `src/AmazonLakeFormation/Models/GetResourceLfTagsRequest.cs` |
| `GetResourceLfTagsResponse` | `src/AmazonLakeFormation/Models/GetResourceLfTagsResponse.cs` |
| `GetResourceLfTagsError` | `src/AmazonLakeFormation/Errors/GetResourceLfTagsError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### GetRlsPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetRlsPolicy(GetRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetRlsPolicyResponse`
- **Result**: `Task<ApiResult<GetRlsPolicyResponse, GetRlsPolicyError>> GetRlsPolicyAsResult(GetRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRlsPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRlsPolicyOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/GetRlsPolicyOperationRequest.cs` |
| `GetRlsPolicyRequest` | `src/AmazonLakeFormation/Models/GetRlsPolicyRequest.cs` |
| `GetRlsPolicyResponse` | `src/AmazonLakeFormation/Models/GetRlsPolicyResponse.cs` |
| `GetRlsPolicyError` | `src/AmazonLakeFormation/Errors/GetRlsPolicyError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### GetTableObjects

- **Auth**: `options.Sigv4`
- **Signature**: `GetTableObjects(GetTableObjectsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetTableObjectsResponse`
- **Result**: `Task<ApiResult<GetTableObjectsResponse, GetTableObjectsError>> GetTableObjectsAsResult(GetTableObjectsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTableObjectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTableObjectsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/GetTableObjectsOperationRequest.cs` |
| `GetTableObjectsRequest` | `src/AmazonLakeFormation/Models/GetTableObjectsRequest.cs` |
| `GetTableObjectsResponse` | `src/AmazonLakeFormation/Models/GetTableObjectsResponse.cs` |
| `GetTableObjectsError` | `src/AmazonLakeFormation/Errors/GetTableObjectsError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### GetTemporaryDataLocationCredentials

- **Auth**: `options.Sigv4`
- **Signature**: `GetTemporaryDataLocationCredentials(GetTemporaryDataLocationCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetTemporaryDataLocationCredentialsResponse`
- **Result**: `Task<ApiResult<GetTemporaryDataLocationCredentialsResponse, GetTemporaryDataLocationCredentialsError>> GetTemporaryDataLocationCredentialsAsResult(GetTemporaryDataLocationCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTemporaryDataLocationCredentialsError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTemporaryDataLocationCredentialsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/GetTemporaryDataLocationCredentialsOperationRequest.cs` |
| `GetTemporaryDataLocationCredentialsRequest` | `src/AmazonLakeFormation/Models/GetTemporaryDataLocationCredentialsRequest.cs` |
| `GetTemporaryDataLocationCredentialsResponse` | `src/AmazonLakeFormation/Models/GetTemporaryDataLocationCredentialsResponse.cs` |
| `GetTemporaryDataLocationCredentialsError` | `src/AmazonLakeFormation/Errors/GetTemporaryDataLocationCredentialsError.cs` |
| `ConflictException` | `src/AmazonLakeFormation/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### GetTemporaryGlueFunctionCredentials

- **Auth**: `options.Sigv4`
- **Signature**: `GetTemporaryGlueFunctionCredentials(GetTemporaryGlueFunctionCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetTemporaryGlueFunctionCredentialsResponse`
- **Result**: `Task<ApiResult<GetTemporaryGlueFunctionCredentialsResponse, GetTemporaryGlueFunctionCredentialsError>> GetTemporaryGlueFunctionCredentialsAsResult(GetTemporaryGlueFunctionCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTemporaryGlueFunctionCredentialsError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTemporaryGlueFunctionCredentialsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/GetTemporaryGlueFunctionCredentialsOperationRequest.cs` |
| `GetTemporaryGlueFunctionCredentialsRequest` | `src/AmazonLakeFormation/Models/GetTemporaryGlueFunctionCredentialsRequest.cs` |
| `GetTemporaryGlueFunctionCredentialsResponse` | `src/AmazonLakeFormation/Models/GetTemporaryGlueFunctionCredentialsResponse.cs` |
| `GetTemporaryGlueFunctionCredentialsError` | `src/AmazonLakeFormation/Errors/GetTemporaryGlueFunctionCredentialsError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### GetTemporaryGluePartitionCredentials

- **Auth**: `options.Sigv4`
- **Signature**: `GetTemporaryGluePartitionCredentials(GetTemporaryGluePartitionCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetTemporaryGluePartitionCredentialsResponse`
- **Result**: `Task<ApiResult<GetTemporaryGluePartitionCredentialsResponse, GetTemporaryGluePartitionCredentialsError>> GetTemporaryGluePartitionCredentialsAsResult(GetTemporaryGluePartitionCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTemporaryGluePartitionCredentialsError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTemporaryGluePartitionCredentialsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/GetTemporaryGluePartitionCredentialsOperationRequest.cs` |
| `GetTemporaryGluePartitionCredentialsRequest` | `src/AmazonLakeFormation/Models/GetTemporaryGluePartitionCredentialsRequest.cs` |
| `GetTemporaryGluePartitionCredentialsResponse` | `src/AmazonLakeFormation/Models/GetTemporaryGluePartitionCredentialsResponse.cs` |
| `GetTemporaryGluePartitionCredentialsError` | `src/AmazonLakeFormation/Errors/GetTemporaryGluePartitionCredentialsError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### GetTemporaryGlueTableCredentials

- **Auth**: `options.Sigv4`
- **Signature**: `GetTemporaryGlueTableCredentials(GetTemporaryGlueTableCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetTemporaryGlueTableCredentialsResponse`
- **Result**: `Task<ApiResult<GetTemporaryGlueTableCredentialsResponse, GetTemporaryGlueTableCredentialsError>> GetTemporaryGlueTableCredentialsAsResult(GetTemporaryGlueTableCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTemporaryGlueTableCredentialsError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTemporaryGlueTableCredentialsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/GetTemporaryGlueTableCredentialsOperationRequest.cs` |
| `GetTemporaryGlueTableCredentialsRequest` | `src/AmazonLakeFormation/Models/GetTemporaryGlueTableCredentialsRequest.cs` |
| `GetTemporaryGlueTableCredentialsResponse` | `src/AmazonLakeFormation/Models/GetTemporaryGlueTableCredentialsResponse.cs` |
| `GetTemporaryGlueTableCredentialsError` | `src/AmazonLakeFormation/Errors/GetTemporaryGlueTableCredentialsError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### GetWorkUnitResults

- **Auth**: `options.Sigv4`
- **Signature**: `GetWorkUnitResults(GetWorkUnitResultsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetWorkUnitResultsResponse`
- **Result**: `Task<ApiResult<GetWorkUnitResultsResponse, GetWorkUnitResultsError>> GetWorkUnitResultsAsResult(GetWorkUnitResultsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWorkUnitResultsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetExpiredException([NotNullWhen(true)] out ExpiredException? value)` [410] · `TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWorkUnitResultsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/GetWorkUnitResultsOperationRequest.cs` |
| `GetWorkUnitResultsRequest` | `src/AmazonLakeFormation/Models/GetWorkUnitResultsRequest.cs` |
| `GetWorkUnitResultsResponse` | `src/AmazonLakeFormation/Models/GetWorkUnitResultsResponse.cs` |
| `GetWorkUnitResultsError` | `src/AmazonLakeFormation/Errors/GetWorkUnitResultsError.cs` |
| `InvalidInputException` | `src/AmazonLakeFormation/Models/InvalidInputException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `ExpiredException` | `src/AmazonLakeFormation/Models/ExpiredException.cs` |
| `ThrottledException` | `src/AmazonLakeFormation/Models/ThrottledException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### GetWorkUnits

- **Auth**: `options.Sigv4`
- **Signature**: `GetWorkUnits(GetWorkUnitsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetWorkUnitsResponse`
- **Result**: `Task<ApiResult<GetWorkUnitsResponse, GetWorkUnitsError>> GetWorkUnitsAsResult(GetWorkUnitsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWorkUnitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetExpiredException([NotNullWhen(true)] out ExpiredException? value)` [410] · `TryGetWorkUnitsNotReadyYetException([NotNullWhen(true)] out WorkUnitsNotReadyYetException? value)` [420] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWorkUnitsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/GetWorkUnitsOperationRequest.cs` |
| `GetWorkUnitsRequest` | `src/AmazonLakeFormation/Models/GetWorkUnitsRequest.cs` |
| `GetWorkUnitsResponse` | `src/AmazonLakeFormation/Models/GetWorkUnitsResponse.cs` |
| `GetWorkUnitsError` | `src/AmazonLakeFormation/Errors/GetWorkUnitsError.cs` |
| `InvalidInputException` | `src/AmazonLakeFormation/Models/InvalidInputException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `ExpiredException` | `src/AmazonLakeFormation/Models/ExpiredException.cs` |
| `WorkUnitsNotReadyYetException` | `src/AmazonLakeFormation/Models/WorkUnitsNotReadyYetException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### ListDataCellsFilter

- **Auth**: `options.Sigv4`
- **Signature**: `ListDataCellsFilter(ListDataCellsFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListDataCellsFilterResponse`
- **Result**: `Task<ApiResult<ListDataCellsFilterResponse, ListDataCellsFilterError>> ListDataCellsFilterAsResult(ListDataCellsFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDataCellsFilterError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataCellsFilterOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/ListDataCellsFilterOperationRequest.cs` |
| `ListDataCellsFilterRequest` | `src/AmazonLakeFormation/Models/ListDataCellsFilterRequest.cs` |
| `ListDataCellsFilterResponse` | `src/AmazonLakeFormation/Models/ListDataCellsFilterResponse.cs` |
| `ListDataCellsFilterError` | `src/AmazonLakeFormation/Errors/ListDataCellsFilterError.cs` |
| `InvalidInputException` | `src/AmazonLakeFormation/Models/InvalidInputException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### ListLakeFormationOptIns

- **Auth**: `options.Sigv4`
- **Signature**: `ListLakeFormationOptIns(ListLakeFormationOptInsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListLakeFormationOptInsResponse`
- **Result**: `Task<ApiResult<ListLakeFormationOptInsResponse, ListLakeFormationOptInsError>> ListLakeFormationOptInsAsResult(ListLakeFormationOptInsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListLakeFormationOptInsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLakeFormationOptInsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/ListLakeFormationOptInsOperationRequest.cs` |
| `ListLakeFormationOptInsRequest` | `src/AmazonLakeFormation/Models/ListLakeFormationOptInsRequest.cs` |
| `ListLakeFormationOptInsResponse` | `src/AmazonLakeFormation/Models/ListLakeFormationOptInsResponse.cs` |
| `ListLakeFormationOptInsError` | `src/AmazonLakeFormation/Errors/ListLakeFormationOptInsError.cs` |
| `InvalidInputException` | `src/AmazonLakeFormation/Models/InvalidInputException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### ListLfTagExpressions

- **Auth**: `options.Sigv4`
- **Signature**: `ListLfTagExpressions(ListLfTagExpressionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListLfTagExpressionsResponse`
- **Result**: `Task<ApiResult<ListLfTagExpressionsResponse, ListLfTagExpressionsError>> ListLfTagExpressionsAsResult(ListLfTagExpressionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListLfTagExpressionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLfTagExpressionsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/ListLfTagExpressionsOperationRequest.cs` |
| `ListLfTagExpressionsRequest` | `src/AmazonLakeFormation/Models/ListLfTagExpressionsRequest.cs` |
| `ListLfTagExpressionsResponse` | `src/AmazonLakeFormation/Models/ListLfTagExpressionsResponse.cs` |
| `ListLfTagExpressionsError` | `src/AmazonLakeFormation/Errors/ListLfTagExpressionsError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### ListLfTags

- **Auth**: `options.Sigv4`
- **Signature**: `ListLfTags(ListLfTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListLfTagsResponse`
- **Result**: `Task<ApiResult<ListLfTagsResponse, ListLfTagsError>> ListLfTagsAsResult(ListLfTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListLfTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLfTagsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/ListLfTagsOperationRequest.cs` |
| `ListLfTagsRequest` | `src/AmazonLakeFormation/Models/ListLfTagsRequest.cs` |
| `ListLfTagsResponse` | `src/AmazonLakeFormation/Models/ListLfTagsResponse.cs` |
| `ListLfTagsError` | `src/AmazonLakeFormation/Errors/ListLfTagsError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### ListRlsPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListRlsPolicies(ListRlsPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListRlsPoliciesResponse`
- **Result**: `Task<ApiResult<ListRlsPoliciesResponse, ListRlsPoliciesError>> ListRlsPoliciesAsResult(ListRlsPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRlsPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRlsPoliciesOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/ListRlsPoliciesOperationRequest.cs` |
| `ListRlsPoliciesRequest` | `src/AmazonLakeFormation/Models/ListRlsPoliciesRequest.cs` |
| `ListRlsPoliciesResponse` | `src/AmazonLakeFormation/Models/ListRlsPoliciesResponse.cs` |
| `ListRlsPoliciesError` | `src/AmazonLakeFormation/Errors/ListRlsPoliciesError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### ListRlsPolicyAttachments

- **Auth**: `options.Sigv4`
- **Signature**: `ListRlsPolicyAttachments(ListRlsPolicyAttachmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListRlsPolicyAttachmentsResponse`
- **Result**: `Task<ApiResult<ListRlsPolicyAttachmentsResponse, ListRlsPolicyAttachmentsError>> ListRlsPolicyAttachmentsAsResult(ListRlsPolicyAttachmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRlsPolicyAttachmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRlsPolicyAttachmentsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/ListRlsPolicyAttachmentsOperationRequest.cs` |
| `ListRlsPolicyAttachmentsRequest` | `src/AmazonLakeFormation/Models/ListRlsPolicyAttachmentsRequest.cs` |
| `ListRlsPolicyAttachmentsResponse` | `src/AmazonLakeFormation/Models/ListRlsPolicyAttachmentsResponse.cs` |
| `ListRlsPolicyAttachmentsError` | `src/AmazonLakeFormation/Errors/ListRlsPolicyAttachmentsError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### ListTableStorageOptimizers

- **Auth**: `options.Sigv4`
- **Signature**: `ListTableStorageOptimizers(ListTableStorageOptimizersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListTableStorageOptimizersResponse`
- **Result**: `Task<ApiResult<ListTableStorageOptimizersResponse, ListTableStorageOptimizersError>> ListTableStorageOptimizersAsResult(ListTableStorageOptimizersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTableStorageOptimizersError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTableStorageOptimizersOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/ListTableStorageOptimizersOperationRequest.cs` |
| `ListTableStorageOptimizersRequest` | `src/AmazonLakeFormation/Models/ListTableStorageOptimizersRequest.cs` |
| `ListTableStorageOptimizersResponse` | `src/AmazonLakeFormation/Models/ListTableStorageOptimizersResponse.cs` |
| `ListTableStorageOptimizersError` | `src/AmazonLakeFormation/Errors/ListTableStorageOptimizersError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### ListTransactions

- **Auth**: `options.Sigv4`
- **Signature**: `ListTransactions(ListTransactionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListTransactionsResponse`
- **Result**: `Task<ApiResult<ListTransactionsResponse, ListTransactionsError>> ListTransactionsAsResult(ListTransactionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTransactionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTransactionsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/ListTransactionsOperationRequest.cs` |
| `ListTransactionsRequest` | `src/AmazonLakeFormation/Models/ListTransactionsRequest.cs` |
| `ListTransactionsResponse` | `src/AmazonLakeFormation/Models/ListTransactionsResponse.cs` |
| `ListTransactionsError` | `src/AmazonLakeFormation/Errors/ListTransactionsError.cs` |
| `InvalidInputException` | `src/AmazonLakeFormation/Models/InvalidInputException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### PutDataLakeSettings

- **Auth**: `options.Sigv4`
- **Signature**: `PutDataLakeSettings(PutDataLakeSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, PutDataLakeSettingsError>> PutDataLakeSettingsAsResult(PutDataLakeSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutDataLakeSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutDataLakeSettingsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/PutDataLakeSettingsOperationRequest.cs` |
| `PutDataLakeSettingsRequest` | `src/AmazonLakeFormation/Models/PutDataLakeSettingsRequest.cs` |
| `PutDataLakeSettingsError` | `src/AmazonLakeFormation/Errors/PutDataLakeSettingsError.cs` |
| `InvalidInputException` | `src/AmazonLakeFormation/Models/InvalidInputException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### RemoveLfTagsFromResource

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveLfTagsFromResource(RemoveLfTagsFromResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RemoveLfTagsFromResourceResponse`
- **Result**: `Task<ApiResult<RemoveLfTagsFromResourceResponse, RemoveLfTagsFromResourceError>> RemoveLfTagsFromResourceAsResult(RemoveLfTagsFromResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveLfTagsFromResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveLfTagsFromResourceOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/RemoveLfTagsFromResourceOperationRequest.cs` |
| `RemoveLfTagsFromResourceRequest` | `src/AmazonLakeFormation/Models/RemoveLfTagsFromResourceRequest.cs` |
| `RemoveLfTagsFromResourceResponse` | `src/AmazonLakeFormation/Models/RemoveLfTagsFromResourceResponse.cs` |
| `RemoveLfTagsFromResourceError` | `src/AmazonLakeFormation/Errors/RemoveLfTagsFromResourceError.cs` |
| `ConcurrentModificationException` | `src/AmazonLakeFormation/Models/ConcurrentModificationException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### SearchDatabasesByLfTags

- **Auth**: `options.Sigv4`
- **Signature**: `SearchDatabasesByLfTags(SearchDatabasesByLfTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchDatabasesByLfTagsResponse`
- **Result**: `Task<ApiResult<SearchDatabasesByLfTagsResponse, SearchDatabasesByLfTagsError>> SearchDatabasesByLfTagsAsResult(SearchDatabasesByLfTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchDatabasesByLfTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchDatabasesByLfTagsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/SearchDatabasesByLfTagsOperationRequest.cs` |
| `SearchDatabasesByLfTagsRequest` | `src/AmazonLakeFormation/Models/SearchDatabasesByLfTagsRequest.cs` |
| `SearchDatabasesByLfTagsResponse` | `src/AmazonLakeFormation/Models/SearchDatabasesByLfTagsResponse.cs` |
| `SearchDatabasesByLfTagsError` | `src/AmazonLakeFormation/Errors/SearchDatabasesByLfTagsError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### SearchTablesByLfTags

- **Auth**: `options.Sigv4`
- **Signature**: `SearchTablesByLfTags(SearchTablesByLfTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchTablesByLfTagsResponse`
- **Result**: `Task<ApiResult<SearchTablesByLfTagsResponse, SearchTablesByLfTagsError>> SearchTablesByLfTagsAsResult(SearchTablesByLfTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchTablesByLfTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchTablesByLfTagsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/SearchTablesByLfTagsOperationRequest.cs` |
| `SearchTablesByLfTagsRequest` | `src/AmazonLakeFormation/Models/SearchTablesByLfTagsRequest.cs` |
| `SearchTablesByLfTagsResponse` | `src/AmazonLakeFormation/Models/SearchTablesByLfTagsResponse.cs` |
| `SearchTablesByLfTagsError` | `src/AmazonLakeFormation/Errors/SearchTablesByLfTagsError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### StartQueryPlanning

- **Auth**: `options.Sigv4`
- **Signature**: `StartQueryPlanning(StartQueryPlanningOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartQueryPlanningResponse`
- **Result**: `Task<ApiResult<StartQueryPlanningResponse, StartQueryPlanningError>> StartQueryPlanningAsResult(StartQueryPlanningOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartQueryPlanningError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value)` [429] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartQueryPlanningOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/StartQueryPlanningOperationRequest.cs` |
| `StartQueryPlanningRequest` | `src/AmazonLakeFormation/Models/StartQueryPlanningRequest.cs` |
| `StartQueryPlanningResponse` | `src/AmazonLakeFormation/Models/StartQueryPlanningResponse.cs` |
| `StartQueryPlanningError` | `src/AmazonLakeFormation/Errors/StartQueryPlanningError.cs` |
| `InvalidInputException` | `src/AmazonLakeFormation/Models/InvalidInputException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `ThrottledException` | `src/AmazonLakeFormation/Models/ThrottledException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### StartTransaction

- **Auth**: `options.Sigv4`
- **Signature**: `StartTransaction(StartTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartTransactionResponse`
- **Result**: `Task<ApiResult<StartTransactionResponse, StartTransactionError>> StartTransactionAsResult(StartTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartTransactionError>` — **Case A (typed)**
- **Error accessors**: `TryGetOperationTimeoutException([NotNullWhen(true)] out OperationTimeoutException? value)` [400] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartTransactionOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/StartTransactionOperationRequest.cs` |
| `StartTransactionRequest` | `src/AmazonLakeFormation/Models/StartTransactionRequest.cs` |
| `StartTransactionResponse` | `src/AmazonLakeFormation/Models/StartTransactionResponse.cs` |
| `StartTransactionError` | `src/AmazonLakeFormation/Errors/StartTransactionError.cs` |
| `OperationTimeoutException` | `src/AmazonLakeFormation/Models/OperationTimeoutException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### UpdateDataCellsFilter

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDataCellsFilter(UpdateDataCellsFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateDataCellsFilterError>> UpdateDataCellsFilterAsResult(UpdateDataCellsFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDataCellsFilterError>` — **Case A (typed)**
- **Error accessors**: `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDataCellsFilterOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/UpdateDataCellsFilterOperationRequest.cs` |
| `UpdateDataCellsFilterRequest` | `src/AmazonLakeFormation/Models/UpdateDataCellsFilterRequest.cs` |
| `UpdateDataCellsFilterError` | `src/AmazonLakeFormation/Errors/UpdateDataCellsFilterError.cs` |
| `ConcurrentModificationException` | `src/AmazonLakeFormation/Models/ConcurrentModificationException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### UpdateLakeFormationIdentityCenterConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLakeFormationIdentityCenterConfiguration(UpdateLakeFormationIdentityCenterConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateLakeFormationIdentityCenterConfigurationError>> UpdateLakeFormationIdentityCenterConfigurationAsResult(UpdateLakeFormationIdentityCenterConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateLakeFormationIdentityCenterConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLakeFormationIdentityCenterConfigurationOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/UpdateLakeFormationIdentityCenterConfigurationOperationRequest.cs` |
| `UpdateLakeFormationIdentityCenterConfigurationRequest` | `src/AmazonLakeFormation/Models/UpdateLakeFormationIdentityCenterConfigurationRequest.cs` |
| `UpdateLakeFormationIdentityCenterConfigurationError` | `src/AmazonLakeFormation/Errors/UpdateLakeFormationIdentityCenterConfigurationError.cs` |
| `ConcurrentModificationException` | `src/AmazonLakeFormation/Models/ConcurrentModificationException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### UpdateLfTag

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLfTag(UpdateLfTagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateLfTagError>> UpdateLfTagAsResult(UpdateLfTagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateLfTagError>` — **Case A (typed)**
- **Error accessors**: `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLfTagOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/UpdateLfTagOperationRequest.cs` |
| `UpdateLfTagRequest` | `src/AmazonLakeFormation/Models/UpdateLfTagRequest.cs` |
| `UpdateLfTagError` | `src/AmazonLakeFormation/Errors/UpdateLfTagError.cs` |
| `ConcurrentModificationException` | `src/AmazonLakeFormation/Models/ConcurrentModificationException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### UpdateLfTagExpression

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLfTagExpression(UpdateLfTagExpressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateLfTagExpressionError>> UpdateLfTagExpressionAsResult(UpdateLfTagExpressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateLfTagExpressionError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLfTagExpressionOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/UpdateLfTagExpressionOperationRequest.cs` |
| `UpdateLfTagExpressionRequest` | `src/AmazonLakeFormation/Models/UpdateLfTagExpressionRequest.cs` |
| `UpdateLfTagExpressionError` | `src/AmazonLakeFormation/Errors/UpdateLfTagExpressionError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### UpdateResource

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateResource(UpdateResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateResourceError>> UpdateResourceAsResult(UpdateResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateResourceOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/UpdateResourceOperationRequest.cs` |
| `UpdateResourceRequest` | `src/AmazonLakeFormation/Models/UpdateResourceRequest.cs` |
| `UpdateResourceError` | `src/AmazonLakeFormation/Errors/UpdateResourceError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### UpdateRlsPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRlsPolicy(UpdateRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateRlsPolicyError>> UpdateRlsPolicyAsResult(UpdateRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRlsPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRlsPolicyOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/UpdateRlsPolicyOperationRequest.cs` |
| `UpdateRlsPolicyRequest` | `src/AmazonLakeFormation/Models/UpdateRlsPolicyRequest.cs` |
| `UpdateRlsPolicyError` | `src/AmazonLakeFormation/Errors/UpdateRlsPolicyError.cs` |
| `ConcurrentModificationException` | `src/AmazonLakeFormation/Models/ConcurrentModificationException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### UpdateTableObjects

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTableObjects(UpdateTableObjectsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateTableObjectsError>> UpdateTableObjectsAsResult(UpdateTableObjectsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateTableObjectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [400] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTableObjectsOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/UpdateTableObjectsOperationRequest.cs` |
| `UpdateTableObjectsRequest` | `src/AmazonLakeFormation/Models/UpdateTableObjectsRequest.cs` |
| `UpdateTableObjectsError` | `src/AmazonLakeFormation/Errors/UpdateTableObjectsError.cs` |
| `ConcurrentModificationException` | `src/AmazonLakeFormation/Models/ConcurrentModificationException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### UpdateTableStorageOptimizer

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTableStorageOptimizer(UpdateTableStorageOptimizerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateTableStorageOptimizerResponse`
- **Result**: `Task<ApiResult<UpdateTableStorageOptimizerResponse, UpdateTableStorageOptimizerError>> UpdateTableStorageOptimizerAsResult(UpdateTableStorageOptimizerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateTableStorageOptimizerError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTableStorageOptimizerOperationRequest` | `src/AmazonLakeFormation/Requests/Operations/UpdateTableStorageOptimizerOperationRequest.cs` |
| `UpdateTableStorageOptimizerRequest` | `src/AmazonLakeFormation/Models/UpdateTableStorageOptimizerRequest.cs` |
| `UpdateTableStorageOptimizerResponse` | `src/AmazonLakeFormation/Models/UpdateTableStorageOptimizerResponse.cs` |
| `UpdateTableStorageOptimizerError` | `src/AmazonLakeFormation/Errors/UpdateTableStorageOptimizerError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

