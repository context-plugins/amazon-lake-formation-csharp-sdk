<!-- Generated file — do not edit; regenerated with the SDK. -->

# Resources — operations

Accessor: `client.Resources` · Source: `src/AmazonLakeFormation/Api/Resources.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeregisterResource

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterResource(DeregisterResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeregisterResourceError>> DeregisterResourceAsResult(DeregisterResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeregisterResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterResourceOperationRequest` | `src/AmazonLakeFormation/Requests/Resources/DeregisterResourceOperationRequest.cs` |
| `DeregisterResourceRequest` | `src/AmazonLakeFormation/Models/DeregisterResourceRequest.cs` |
| `DeregisterResourceError` | `src/AmazonLakeFormation/Errors/DeregisterResourceError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### DescribeResource

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeResource(DescribeResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeResourceResponse`
- **Result**: `Task<ApiResult<DescribeResourceResponse, DescribeResourceError>> DescribeResourceAsResult(DescribeResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetEntityNotFoundException([NotNullWhen(true)] out EntityNotFoundException? value)` [400] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeResourceOperationRequest` | `src/AmazonLakeFormation/Requests/Resources/DescribeResourceOperationRequest.cs` |
| `DescribeResourceRequest` | `src/AmazonLakeFormation/Models/DescribeResourceRequest.cs` |
| `DescribeResourceResponse` | `src/AmazonLakeFormation/Models/DescribeResourceResponse.cs` |
| `DescribeResourceError` | `src/AmazonLakeFormation/Errors/DescribeResourceError.cs` |
| `EntityNotFoundException` | `src/AmazonLakeFormation/Models/EntityNotFoundException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### GrantPermissions

- **Auth**: `options.Sigv4`
- **Signature**: `GrantPermissions(GrantPermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, GrantPermissionsError>> GrantPermissionsAsResult(GrantPermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GrantPermissionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GrantPermissionsOperationRequest` | `src/AmazonLakeFormation/Requests/Resources/GrantPermissionsOperationRequest.cs` |
| `GrantPermissionsRequest` | `src/AmazonLakeFormation/Models/GrantPermissionsRequest.cs` |
| `GrantPermissionsError` | `src/AmazonLakeFormation/Errors/GrantPermissionsError.cs` |
| `ConcurrentModificationException` | `src/AmazonLakeFormation/Models/ConcurrentModificationException.cs` |

### ListPermissions

- **Auth**: `options.Sigv4`
- **Signature**: `ListPermissions(ListPermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListPermissionsResponse`
- **Result**: `Task<ApiResult<ListPermissionsResponse, ListPermissionsError>> ListPermissionsAsResult(ListPermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPermissionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPermissionsOperationRequest` | `src/AmazonLakeFormation/Requests/Resources/ListPermissionsOperationRequest.cs` |
| `ListPermissionsRequest` | `src/AmazonLakeFormation/Models/ListPermissionsRequest.cs` |
| `ListPermissionsResponse` | `src/AmazonLakeFormation/Models/ListPermissionsResponse.cs` |
| `ListPermissionsError` | `src/AmazonLakeFormation/Errors/ListPermissionsError.cs` |
| `InvalidInputException` | `src/AmazonLakeFormation/Models/InvalidInputException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### ListResources

- **Auth**: `options.Sigv4`
- **Signature**: `ListResources(ListResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListResourcesResponse`
- **Result**: `Task<ApiResult<ListResourcesResponse, ListResourcesError>> ListResourcesAsResult(ListResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListResourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListResourcesOperationRequest` | `src/AmazonLakeFormation/Requests/Resources/ListResourcesOperationRequest.cs` |
| `ListResourcesRequest` | `src/AmazonLakeFormation/Models/ListResourcesRequest.cs` |
| `ListResourcesResponse` | `src/AmazonLakeFormation/Models/ListResourcesResponse.cs` |
| `ListResourcesError` | `src/AmazonLakeFormation/Errors/ListResourcesError.cs` |
| `InvalidInputException` | `src/AmazonLakeFormation/Models/InvalidInputException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### RegisterResource

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterResource(RegisterResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, RegisterResourceError>> RegisterResourceAsResult(RegisterResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetAlreadyExistsException([NotNullWhen(true)] out AlreadyExistsException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServiceException([NotNullWhen(true)] out InternalServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterResourceOperationRequest` | `src/AmazonLakeFormation/Requests/Resources/RegisterResourceOperationRequest.cs` |
| `RegisterResourceRequest` | `src/AmazonLakeFormation/Models/RegisterResourceRequest.cs` |
| `RegisterResourceError` | `src/AmazonLakeFormation/Errors/RegisterResourceError.cs` |
| `AlreadyExistsException` | `src/AmazonLakeFormation/Models/AlreadyExistsException.cs` |
| `AccessDeniedException` | `src/AmazonLakeFormation/Models/AccessDeniedException.cs` |
| `InternalServiceException` | `src/AmazonLakeFormation/Models/InternalServiceException.cs` |

### RevokePermissions

- **Auth**: `options.Sigv4`
- **Signature**: `RevokePermissions(RevokePermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, RevokePermissionsError>> RevokePermissionsAsResult(RevokePermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RevokePermissionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetConcurrentModificationException([NotNullWhen(true)] out ConcurrentModificationException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RevokePermissionsOperationRequest` | `src/AmazonLakeFormation/Requests/Resources/RevokePermissionsOperationRequest.cs` |
| `RevokePermissionsRequest` | `src/AmazonLakeFormation/Models/RevokePermissionsRequest.cs` |
| `RevokePermissionsError` | `src/AmazonLakeFormation/Errors/RevokePermissionsError.cs` |
| `ConcurrentModificationException` | `src/AmazonLakeFormation/Models/ConcurrentModificationException.cs` |

