# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonLakeFormationClient](src/AmazonLakeFormation/AmazonLakeFormationClient.cs)

## Operations

> Source: [Operations](src/AmazonLakeFormation/Api/Operations.cs)

<details>
<summary><code>Task&lt;AddLfTagsToResourceResponse&gt; AddLfTagsToResource(AddLfTagsToResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches one or more LF-tags to an existing resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AddLfTagsToResource(new AddLfTagsToResourceOperationRequest());
    // TODO: Handle 'response' of type AddLfTagsToResourceResponse
}
catch (ApiException<AddLfTagsToResourceError> ex)
{
    if (ex.Error.TryGetConcurrentModificationException(out var error))
    {
        // TODO: Handle 'error' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AddLfTagsToResourceAsResult(new AddLfTagsToResourceOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AddLfTagsToResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConcurrentModificationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddLfTagsToResourceOperationRequest](src/AmazonLakeFormation/Requests/Operations/AddLfTagsToResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddLfTagsToResourceResponse](src/AmazonLakeFormation/Models/AddLfTagsToResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[AddLfTagsToResourceError](src/AmazonLakeFormation/Errors/AddLfTagsToResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AddLfTagsToResourceResponse, AddLfTagsToResourceError&gt;&gt; AddLfTagsToResourceAsResult(AddLfTagsToResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AssumeDecoratedRoleWithSamlResponse&gt; AssumeDecoratedRoleWithSaml(AssumeDecoratedRoleWithSamlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows a caller to assume an IAM role decorated as the SAML user specified in the SAML assertion included in the request. This decoration allows Lake Formation to enforce access policies against the SAML users and groups. This API operation requires SAML federation setup in the caller’s account as it can only be called with valid SAML assertions. Lake Formation does not scope down the permission of the assumed role. All permissions attached to the role via the SAML federation setup will be included in the role session. This decorated role is expected to access data in Amazon S3 by getting temporary access from Lake Formation which is authorized via the virtual API GetDataAccess. Therefore, all SAML roles that can be assumed via AssumeDecoratedRoleWithSAML must at a minimum include lakeformation:GetDataAccess in their role policies. A typical IAM policy attached to such a role would include the following actions: glue:*Database* glue:*Table* glue:*Partition* glue:*UserDefinedFunction* lakeformation:GetDataAccess

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AssumeDecoratedRoleWithSaml(
        new AssumeDecoratedRoleWithSamlOperationRequest());
    // TODO: Handle 'response' of type AssumeDecoratedRoleWithSamlResponse
}
catch (ApiException<AssumeDecoratedRoleWithSamlError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AssumeDecoratedRoleWithSamlAsResult(
    new AssumeDecoratedRoleWithSamlOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AssumeDecoratedRoleWithSamlResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssumeDecoratedRoleWithSamlOperationRequest](src/AmazonLakeFormation/Requests/Operations/AssumeDecoratedRoleWithSamlOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssumeDecoratedRoleWithSamlResponse](src/AmazonLakeFormation/Models/AssumeDecoratedRoleWithSamlResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[AssumeDecoratedRoleWithSamlError](src/AmazonLakeFormation/Errors/AssumeDecoratedRoleWithSamlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AssumeDecoratedRoleWithSamlResponse, AssumeDecoratedRoleWithSamlError&gt;&gt; AssumeDecoratedRoleWithSamlAsResult(AssumeDecoratedRoleWithSamlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AttachRlsPolicy(AttachRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches a row-level security policy to a resource for a principal. When the principal queries the resource, Lake Formation applies the policy's filter expression so that only the permitted rows are returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AttachRlsPolicy(new AttachRlsPolicyOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AttachRlsPolicyError> ex)
{
    if (ex.Error.TryGetAlreadyExistsException(out var error))
    {
        // TODO: Handle 'error' of type AlreadyExistsException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AttachRlsPolicyAsResult(new AttachRlsPolicyOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAlreadyExistsException(out var payload))
    {
        // TODO: Handle 'payload' of type AlreadyExistsException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachRlsPolicyOperationRequest](src/AmazonLakeFormation/Requests/Operations/AttachRlsPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[AttachRlsPolicyError](src/AmazonLakeFormation/Errors/AttachRlsPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, AttachRlsPolicyError&gt;&gt; AttachRlsPolicyAsResult(AttachRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGrantPermissionsResponse&gt; BatchGrantPermissions(BatchGrantPermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Batch operation to grant permissions to the principal.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchGrantPermissions(new BatchGrantPermissionsOperationRequest());
    // TODO: Handle 'response' of type BatchGrantPermissionsResponse
}
catch (ApiException<BatchGrantPermissionsError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.BatchGrantPermissionsAsResult(new BatchGrantPermissionsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGrantPermissionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidInputException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGrantPermissionsOperationRequest](src/AmazonLakeFormation/Requests/Operations/BatchGrantPermissionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGrantPermissionsResponse](src/AmazonLakeFormation/Models/BatchGrantPermissionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[BatchGrantPermissionsError](src/AmazonLakeFormation/Errors/BatchGrantPermissionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGrantPermissionsResponse, BatchGrantPermissionsError&gt;&gt; BatchGrantPermissionsAsResult(BatchGrantPermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchRevokePermissionsResponse&gt; BatchRevokePermissions(BatchRevokePermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Batch operation to revoke permissions from the principal.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchRevokePermissions(new BatchRevokePermissionsOperationRequest());
    // TODO: Handle 'response' of type BatchRevokePermissionsResponse
}
catch (ApiException<BatchRevokePermissionsError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.BatchRevokePermissionsAsResult(new BatchRevokePermissionsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchRevokePermissionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidInputException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchRevokePermissionsOperationRequest](src/AmazonLakeFormation/Requests/Operations/BatchRevokePermissionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchRevokePermissionsResponse](src/AmazonLakeFormation/Models/BatchRevokePermissionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[BatchRevokePermissionsError](src/AmazonLakeFormation/Errors/BatchRevokePermissionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchRevokePermissionsResponse, BatchRevokePermissionsError&gt;&gt; BatchRevokePermissionsAsResult(BatchRevokePermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CancelTransaction(CancelTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attempts to cancel the specified transaction. Returns an exception if the transaction was previously committed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CancelTransaction(new CancelTransactionOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CancelTransactionError> ex)
{
    if (ex.Error.TryGetConcurrentModificationException(out var error))
    {
        // TODO: Handle 'error' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CancelTransactionAsResult(new CancelTransactionOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConcurrentModificationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelTransactionOperationRequest](src/AmazonLakeFormation/Requests/Operations/CancelTransactionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[CancelTransactionError](src/AmazonLakeFormation/Errors/CancelTransactionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, CancelTransactionError&gt;&gt; CancelTransactionAsResult(CancelTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CommitTransactionResponse&gt; CommitTransaction(CommitTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attempts to commit the specified transaction. Returns an exception if the transaction was previously aborted. This API action is idempotent if called multiple times for the same transaction.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CommitTransaction(new CommitTransactionOperationRequest());
    // TODO: Handle 'response' of type CommitTransactionResponse
}
catch (ApiException<CommitTransactionError> ex)
{
    if (ex.Error.TryGetConcurrentModificationException(out var error))
    {
        // TODO: Handle 'error' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CommitTransactionAsResult(new CommitTransactionOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CommitTransactionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConcurrentModificationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CommitTransactionOperationRequest](src/AmazonLakeFormation/Requests/Operations/CommitTransactionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CommitTransactionResponse](src/AmazonLakeFormation/Models/CommitTransactionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[CommitTransactionError](src/AmazonLakeFormation/Errors/CommitTransactionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CommitTransactionResponse, CommitTransactionError&gt;&gt; CommitTransactionAsResult(CommitTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CreateDataCellsFilter(CreateDataCellsFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a data cell filter to allow one to grant access to certain columns on certain rows.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateDataCellsFilter(new CreateDataCellsFilterOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CreateDataCellsFilterError> ex)
{
    if (ex.Error.TryGetAlreadyExistsException(out var error))
    {
        // TODO: Handle 'error' of type AlreadyExistsException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateDataCellsFilterAsResult(new CreateDataCellsFilterOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAlreadyExistsException(out var payload))
    {
        // TODO: Handle 'payload' of type AlreadyExistsException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDataCellsFilterOperationRequest](src/AmazonLakeFormation/Requests/Operations/CreateDataCellsFilterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[CreateDataCellsFilterError](src/AmazonLakeFormation/Errors/CreateDataCellsFilterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, CreateDataCellsFilterError&gt;&gt; CreateDataCellsFilterAsResult(CreateDataCellsFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CreateLfTag(CreateLfTagRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an LF-tag with the specified name and values.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateLfTag(new CreateLfTagRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CreateLfTagError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateLfTagAsResult(new CreateLfTagRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLfTagRequest](src/AmazonLakeFormation/Requests/Operations/CreateLfTagRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[CreateLfTagError](src/AmazonLakeFormation/Errors/CreateLfTagError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, CreateLfTagError&gt;&gt; CreateLfTagAsResult(CreateLfTagRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CreateLfTagExpression(CreateLfTagExpressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new LF-Tag expression with the provided name, description, catalog ID, and expression body. This call fails if a LF-Tag expression with the same name already exists in the caller’s account or if the underlying LF-Tags don't exist. To call this API operation, caller needs the following Lake Formation permissions: CREATE_LF_TAG_EXPRESSION on the root catalog resource. GRANT_WITH_LF_TAG_EXPRESSION on all underlying LF-Tag key:value pairs included in the expression.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateLfTagExpression(new CreateLfTagExpressionOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CreateLfTagExpressionError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateLfTagExpressionAsResult(new CreateLfTagExpressionOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLfTagExpressionOperationRequest](src/AmazonLakeFormation/Requests/Operations/CreateLfTagExpressionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[CreateLfTagExpressionError](src/AmazonLakeFormation/Errors/CreateLfTagExpressionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, CreateLfTagExpressionError&gt;&gt; CreateLfTagExpressionAsResult(CreateLfTagExpressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateLakeFormationIdentityCenterConfigurationResponse&gt; CreateLakeFormationIdentityCenterConfiguration(CreateLakeFormationIdentityCenterConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an IAM Identity Center connection with Lake Formation to allow IAM Identity Center users and groups to access Data Catalog resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateLakeFormationIdentityCenterConfiguration(
        new CreateLakeFormationIdentityCenterConfigurationOperationRequest());
    // TODO: Handle 'response' of type CreateLakeFormationIdentityCenterConfigurationResponse
}
catch (ApiException<CreateLakeFormationIdentityCenterConfigurationError> ex)
{
    if (ex.Error.TryGetAlreadyExistsException(out var error))
    {
        // TODO: Handle 'error' of type AlreadyExistsException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateLakeFormationIdentityCenterConfigurationAsResult(
    new CreateLakeFormationIdentityCenterConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateLakeFormationIdentityCenterConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAlreadyExistsException(out var payload))
    {
        // TODO: Handle 'payload' of type AlreadyExistsException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLakeFormationIdentityCenterConfigurationOperationRequest](src/AmazonLakeFormation/Requests/Operations/CreateLakeFormationIdentityCenterConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateLakeFormationIdentityCenterConfigurationResponse](src/AmazonLakeFormation/Models/CreateLakeFormationIdentityCenterConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[CreateLakeFormationIdentityCenterConfigurationError](src/AmazonLakeFormation/Errors/CreateLakeFormationIdentityCenterConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateLakeFormationIdentityCenterConfigurationResponse, CreateLakeFormationIdentityCenterConfigurationError&gt;&gt; CreateLakeFormationIdentityCenterConfigurationAsResult(CreateLakeFormationIdentityCenterConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CreateLakeFormationOptIn(CreateLakeFormationOptInOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enforce Lake Formation permissions for the given databases, tables, and principals.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateLakeFormationOptIn(new CreateLakeFormationOptInOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CreateLakeFormationOptInError> ex)
{
    if (ex.Error.TryGetConcurrentModificationException(out var error))
    {
        // TODO: Handle 'error' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateLakeFormationOptInAsResult(new CreateLakeFormationOptInOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConcurrentModificationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLakeFormationOptInOperationRequest](src/AmazonLakeFormation/Requests/Operations/CreateLakeFormationOptInOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[CreateLakeFormationOptInError](src/AmazonLakeFormation/Errors/CreateLakeFormationOptInError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, CreateLakeFormationOptInError&gt;&gt; CreateLakeFormationOptInAsResult(CreateLakeFormationOptInOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CreateRlsPolicy(CreateRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a row-level security (RLS) policy. A row-level security policy defines a filter expression that Lake Formation evaluates to determine which rows of a table a principal is allowed to see. The policy is created independently of any resource, and is later associated with a resource and principal using AttachRLSPolicy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateRlsPolicy(new CreateRlsPolicyOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CreateRlsPolicyError> ex)
{
    if (ex.Error.TryGetAlreadyExistsException(out var error))
    {
        // TODO: Handle 'error' of type AlreadyExistsException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateRlsPolicyAsResult(new CreateRlsPolicyOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAlreadyExistsException(out var payload))
    {
        // TODO: Handle 'payload' of type AlreadyExistsException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRlsPolicyOperationRequest](src/AmazonLakeFormation/Requests/Operations/CreateRlsPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[CreateRlsPolicyError](src/AmazonLakeFormation/Errors/CreateRlsPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, CreateRlsPolicyError&gt;&gt; CreateRlsPolicyAsResult(CreateRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteDataCellsFilter(DeleteDataCellsFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a data cell filter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteDataCellsFilter(new DeleteDataCellsFilterOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteDataCellsFilterError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteDataCellsFilterAsResult(new DeleteDataCellsFilterOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDataCellsFilterOperationRequest](src/AmazonLakeFormation/Requests/Operations/DeleteDataCellsFilterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[DeleteDataCellsFilterError](src/AmazonLakeFormation/Errors/DeleteDataCellsFilterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteDataCellsFilterError&gt;&gt; DeleteDataCellsFilterAsResult(DeleteDataCellsFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteLfTag(DeleteLfTagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an LF-tag by its key name. The operation fails if the specified tag key doesn't exist. When you delete an LF-Tag: The associated LF-Tag policy becomes invalid. Resources that had this tag assigned will no longer have the tag policy applied to them.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteLfTag(new DeleteLfTagOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteLfTagError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteLfTagAsResult(new DeleteLfTagOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLfTagOperationRequest](src/AmazonLakeFormation/Requests/Operations/DeleteLfTagOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[DeleteLfTagError](src/AmazonLakeFormation/Errors/DeleteLfTagError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteLfTagError&gt;&gt; DeleteLfTagAsResult(DeleteLfTagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteLfTagExpression(DeleteLfTagExpressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the LF-Tag expression. The caller must be a data lake admin or have DROP permissions on the LF-Tag expression. Deleting a LF-Tag expression will also delete all LFTagPolicy permissions referencing the LF-Tag expression.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteLfTagExpression(new DeleteLfTagExpressionOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteLfTagExpressionError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteLfTagExpressionAsResult(new DeleteLfTagExpressionOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLfTagExpressionOperationRequest](src/AmazonLakeFormation/Requests/Operations/DeleteLfTagExpressionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[DeleteLfTagExpressionError](src/AmazonLakeFormation/Errors/DeleteLfTagExpressionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteLfTagExpressionError&gt;&gt; DeleteLfTagExpressionAsResult(DeleteLfTagExpressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteLakeFormationIdentityCenterConfiguration(DeleteLakeFormationIdentityCenterConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an IAM Identity Center connection with Lake Formation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteLakeFormationIdentityCenterConfiguration(
        new DeleteLakeFormationIdentityCenterConfigurationOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteLakeFormationIdentityCenterConfigurationError> ex)
{
    if (ex.Error.TryGetConcurrentModificationException(out var error))
    {
        // TODO: Handle 'error' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteLakeFormationIdentityCenterConfigurationAsResult(
    new DeleteLakeFormationIdentityCenterConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConcurrentModificationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLakeFormationIdentityCenterConfigurationOperationRequest](src/AmazonLakeFormation/Requests/Operations/DeleteLakeFormationIdentityCenterConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[DeleteLakeFormationIdentityCenterConfigurationError](src/AmazonLakeFormation/Errors/DeleteLakeFormationIdentityCenterConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteLakeFormationIdentityCenterConfigurationError&gt;&gt; DeleteLakeFormationIdentityCenterConfigurationAsResult(DeleteLakeFormationIdentityCenterConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteLakeFormationOptIn(DeleteLakeFormationOptInOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove the Lake Formation permissions enforcement of the given databases, tables, and principals.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteLakeFormationOptIn(new DeleteLakeFormationOptInOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteLakeFormationOptInError> ex)
{
    if (ex.Error.TryGetConcurrentModificationException(out var error))
    {
        // TODO: Handle 'error' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteLakeFormationOptInAsResult(new DeleteLakeFormationOptInOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConcurrentModificationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLakeFormationOptInOperationRequest](src/AmazonLakeFormation/Requests/Operations/DeleteLakeFormationOptInOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[DeleteLakeFormationOptInError](src/AmazonLakeFormation/Errors/DeleteLakeFormationOptInError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteLakeFormationOptInError&gt;&gt; DeleteLakeFormationOptInAsResult(DeleteLakeFormationOptInOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteObjectsOnCancel(DeleteObjectsOnCancelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

For a specific governed table, provides a list of Amazon S3 objects that will be written during the current transaction and that can be automatically deleted if the transaction is canceled. Without this call, no Amazon S3 objects are automatically deleted when a transaction cancels. The Glue ETL library function write_dynamic_frame.from_catalog() includes an option to automatically call DeleteObjectsOnCancel before writes. For more information, see Rolling Back Amazon S3 Writes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteObjectsOnCancel(new DeleteObjectsOnCancelOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteObjectsOnCancelError> ex)
{
    if (ex.Error.TryGetConcurrentModificationException(out var error))
    {
        // TODO: Handle 'error' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteObjectsOnCancelAsResult(new DeleteObjectsOnCancelOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConcurrentModificationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteObjectsOnCancelOperationRequest](src/AmazonLakeFormation/Requests/Operations/DeleteObjectsOnCancelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[DeleteObjectsOnCancelError](src/AmazonLakeFormation/Errors/DeleteObjectsOnCancelError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteObjectsOnCancelError&gt;&gt; DeleteObjectsOnCancelAsResult(DeleteObjectsOnCancelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteRlsPolicy(DeleteRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a row-level security policy. Any active attachments of the policy are automatically removed as part of the deletion, so you do not need to detach the policy first.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteRlsPolicy(new DeleteRlsPolicyOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteRlsPolicyError> ex)
{
    if (ex.Error.TryGetConcurrentModificationException(out var error))
    {
        // TODO: Handle 'error' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteRlsPolicyAsResult(new DeleteRlsPolicyOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConcurrentModificationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRlsPolicyOperationRequest](src/AmazonLakeFormation/Requests/Operations/DeleteRlsPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[DeleteRlsPolicyError](src/AmazonLakeFormation/Errors/DeleteRlsPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteRlsPolicyError&gt;&gt; DeleteRlsPolicyAsResult(DeleteRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeLakeFormationIdentityCenterConfigurationResponse&gt; DescribeLakeFormationIdentityCenterConfiguration(DescribeLakeFormationIdentityCenterConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the instance ARN and application ARN for the connection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeLakeFormationIdentityCenterConfiguration(
        new DescribeLakeFormationIdentityCenterConfigurationOperationRequest());
    // TODO: Handle 'response' of type DescribeLakeFormationIdentityCenterConfigurationResponse
}
catch (ApiException<DescribeLakeFormationIdentityCenterConfigurationError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeLakeFormationIdentityCenterConfigurationAsResult(
    new DescribeLakeFormationIdentityCenterConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeLakeFormationIdentityCenterConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLakeFormationIdentityCenterConfigurationOperationRequest](src/AmazonLakeFormation/Requests/Operations/DescribeLakeFormationIdentityCenterConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeLakeFormationIdentityCenterConfigurationResponse](src/AmazonLakeFormation/Models/DescribeLakeFormationIdentityCenterConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[DescribeLakeFormationIdentityCenterConfigurationError](src/AmazonLakeFormation/Errors/DescribeLakeFormationIdentityCenterConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeLakeFormationIdentityCenterConfigurationResponse, DescribeLakeFormationIdentityCenterConfigurationError&gt;&gt; DescribeLakeFormationIdentityCenterConfigurationAsResult(DescribeLakeFormationIdentityCenterConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeTransactionResponse&gt; DescribeTransaction(DescribeTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the details of a single transaction.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeTransaction(new DescribeTransactionOperationRequest());
    // TODO: Handle 'response' of type DescribeTransactionResponse
}
catch (ApiException<DescribeTransactionError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeTransactionAsResult(new DescribeTransactionOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeTransactionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTransactionOperationRequest](src/AmazonLakeFormation/Requests/Operations/DescribeTransactionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeTransactionResponse](src/AmazonLakeFormation/Models/DescribeTransactionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[DescribeTransactionError](src/AmazonLakeFormation/Errors/DescribeTransactionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeTransactionResponse, DescribeTransactionError&gt;&gt; DescribeTransactionAsResult(DescribeTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DetachRlsPolicy(DetachRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Detaches a row-level security policy from a resource for a principal. After the policy is detached, its filter expression is no longer applied to the principal's queries on that resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DetachRlsPolicy(new DetachRlsPolicyOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DetachRlsPolicyError> ex)
{
    if (ex.Error.TryGetConcurrentModificationException(out var error))
    {
        // TODO: Handle 'error' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DetachRlsPolicyAsResult(new DetachRlsPolicyOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConcurrentModificationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachRlsPolicyOperationRequest](src/AmazonLakeFormation/Requests/Operations/DetachRlsPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[DetachRlsPolicyError](src/AmazonLakeFormation/Errors/DetachRlsPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DetachRlsPolicyError&gt;&gt; DetachRlsPolicyAsResult(DetachRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ExtendTransaction(ExtendTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Indicates to the service that the specified transaction is still active and should not be treated as idle and aborted. Write transactions that remain idle for a long period are automatically aborted unless explicitly extended.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ExtendTransaction(new ExtendTransactionOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ExtendTransactionError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ExtendTransactionAsResult(new ExtendTransactionOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExtendTransactionOperationRequest](src/AmazonLakeFormation/Requests/Operations/ExtendTransactionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[ExtendTransactionError](src/AmazonLakeFormation/Errors/ExtendTransactionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, ExtendTransactionError&gt;&gt; ExtendTransactionAsResult(ExtendTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDataCellsFilterResponse&gt; GetDataCellsFilter(GetDataCellsFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a data cells filter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetDataCellsFilter(new GetDataCellsFilterOperationRequest());
    // TODO: Handle 'response' of type GetDataCellsFilterResponse
}
catch (ApiException<GetDataCellsFilterError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetDataCellsFilterAsResult(new GetDataCellsFilterOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDataCellsFilterResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataCellsFilterOperationRequest](src/AmazonLakeFormation/Requests/Operations/GetDataCellsFilterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDataCellsFilterResponse](src/AmazonLakeFormation/Models/GetDataCellsFilterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[GetDataCellsFilterError](src/AmazonLakeFormation/Errors/GetDataCellsFilterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDataCellsFilterResponse, GetDataCellsFilterError&gt;&gt; GetDataCellsFilterAsResult(GetDataCellsFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDataLakePrincipalResponse&gt; GetDataLakePrincipal(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the identity of the invoking principal.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetDataLakePrincipal();
    // TODO: Handle 'response' of type GetDataLakePrincipalResponse
}
catch (ApiException<GetDataLakePrincipalError> ex)
{
    if (ex.Error.TryGetOperationTimeoutException(out var error))
    {
        // TODO: Handle 'error' of type OperationTimeoutException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetDataLakePrincipalAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDataLakePrincipalResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetOperationTimeoutException(out var payload))
    {
        // TODO: Handle 'payload' of type OperationTimeoutException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDataLakePrincipalResponse](src/AmazonLakeFormation/Models/GetDataLakePrincipalResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[GetDataLakePrincipalError](src/AmazonLakeFormation/Errors/GetDataLakePrincipalError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDataLakePrincipalResponse, GetDataLakePrincipalError&gt;&gt; GetDataLakePrincipalAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDataLakeSettingsResponse&gt; GetDataLakeSettings(GetDataLakeSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the list of the data lake administrators of a Lake Formation-managed data lake.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetDataLakeSettings(new GetDataLakeSettingsOperationRequest());
    // TODO: Handle 'response' of type GetDataLakeSettingsResponse
}
catch (ApiException<GetDataLakeSettingsError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetDataLakeSettingsAsResult(new GetDataLakeSettingsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDataLakeSettingsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataLakeSettingsOperationRequest](src/AmazonLakeFormation/Requests/Operations/GetDataLakeSettingsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDataLakeSettingsResponse](src/AmazonLakeFormation/Models/GetDataLakeSettingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[GetDataLakeSettingsError](src/AmazonLakeFormation/Errors/GetDataLakeSettingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDataLakeSettingsResponse, GetDataLakeSettingsError&gt;&gt; GetDataLakeSettingsAsResult(GetDataLakeSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEffectivePermissionsForPathResponse&gt; GetEffectivePermissionsForPath(GetEffectivePermissionsForPathOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the Lake Formation permissions for a specified table or database resource located at a path in Amazon S3. GetEffectivePermissionsForPath will not return databases and tables if the catalog is encrypted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetEffectivePermissionsForPath(
        new GetEffectivePermissionsForPathOperationRequest());
    // TODO: Handle 'response' of type GetEffectivePermissionsForPathResponse
}
catch (ApiException<GetEffectivePermissionsForPathError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetEffectivePermissionsForPathAsResult(
    new GetEffectivePermissionsForPathOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetEffectivePermissionsForPathResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEffectivePermissionsForPathOperationRequest](src/AmazonLakeFormation/Requests/Operations/GetEffectivePermissionsForPathOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEffectivePermissionsForPathResponse](src/AmazonLakeFormation/Models/GetEffectivePermissionsForPathResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[GetEffectivePermissionsForPathError](src/AmazonLakeFormation/Errors/GetEffectivePermissionsForPathError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetEffectivePermissionsForPathResponse, GetEffectivePermissionsForPathError&gt;&gt; GetEffectivePermissionsForPathAsResult(GetEffectivePermissionsForPathOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetGlueFunctionSessionContextResponse&gt; GetGlueFunctionSessionContext(GetGlueFunctionSessionContextOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a session context for one or more user-defined functions that an integrated analytics engine runs together in a job. You must have the EXECUTE permission on every function in the list. While the session context is in use, if you don't have full SELECT permission on a table, the job can read the table only if every function in the session has the SELECT permission on it. Lake Formation enforces this check. To use this operation, you must have the lakeformation:GetDataAccess permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetGlueFunctionSessionContext(
        new GetGlueFunctionSessionContextOperationRequest());
    // TODO: Handle 'response' of type GetGlueFunctionSessionContextResponse
}
catch (ApiException<GetGlueFunctionSessionContextError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetGlueFunctionSessionContextAsResult(
    new GetGlueFunctionSessionContextOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetGlueFunctionSessionContextResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGlueFunctionSessionContextOperationRequest](src/AmazonLakeFormation/Requests/Operations/GetGlueFunctionSessionContextOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetGlueFunctionSessionContextResponse](src/AmazonLakeFormation/Models/GetGlueFunctionSessionContextResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[GetGlueFunctionSessionContextError](src/AmazonLakeFormation/Errors/GetGlueFunctionSessionContextError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetGlueFunctionSessionContextResponse, GetGlueFunctionSessionContextError&gt;&gt; GetGlueFunctionSessionContextAsResult(GetGlueFunctionSessionContextOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetLfTagResponse&gt; GetLfTag(GetLfTagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an LF-tag definition.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetLfTag(new GetLfTagOperationRequest());
    // TODO: Handle 'response' of type GetLfTagResponse
}
catch (ApiException<GetLfTagError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetLfTagAsResult(new GetLfTagOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetLfTagResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLfTagOperationRequest](src/AmazonLakeFormation/Requests/Operations/GetLfTagOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLfTagResponse](src/AmazonLakeFormation/Models/GetLfTagResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[GetLfTagError](src/AmazonLakeFormation/Errors/GetLfTagError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetLfTagResponse, GetLfTagError&gt;&gt; GetLfTagAsResult(GetLfTagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetLfTagExpressionResponse&gt; GetLfTagExpression(GetLfTagExpressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the details about the LF-Tag expression. The caller must be a data lake admin or must have DESCRIBE permission on the LF-Tag expression resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetLfTagExpression(new GetLfTagExpressionOperationRequest());
    // TODO: Handle 'response' of type GetLfTagExpressionResponse
}
catch (ApiException<GetLfTagExpressionError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetLfTagExpressionAsResult(new GetLfTagExpressionOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetLfTagExpressionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLfTagExpressionOperationRequest](src/AmazonLakeFormation/Requests/Operations/GetLfTagExpressionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLfTagExpressionResponse](src/AmazonLakeFormation/Models/GetLfTagExpressionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[GetLfTagExpressionError](src/AmazonLakeFormation/Errors/GetLfTagExpressionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetLfTagExpressionResponse, GetLfTagExpressionError&gt;&gt; GetLfTagExpressionAsResult(GetLfTagExpressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetQueryStateResponse&gt; GetQueryState(GetQueryStateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the state of a query previously submitted. Clients are expected to poll GetQueryState to monitor the current state of the planning before retrieving the work units. A query state is only visible to the principal that made the initial call to StartQueryPlanning.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetQueryState(new GetQueryStateOperationRequest());
    // TODO: Handle 'response' of type GetQueryStateResponse
}
catch (ApiException<GetQueryStateError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetQueryStateAsResult(new GetQueryStateOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetQueryStateResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidInputException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetQueryStateOperationRequest](src/AmazonLakeFormation/Requests/Operations/GetQueryStateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetQueryStateResponse](src/AmazonLakeFormation/Models/GetQueryStateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[GetQueryStateError](src/AmazonLakeFormation/Errors/GetQueryStateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetQueryStateResponse, GetQueryStateError&gt;&gt; GetQueryStateAsResult(GetQueryStateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetQueryStatisticsResponse&gt; GetQueryStatistics(GetQueryStatisticsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves statistics on the planning and execution of a query.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetQueryStatistics(new GetQueryStatisticsOperationRequest());
    // TODO: Handle 'response' of type GetQueryStatisticsResponse
}
catch (ApiException<GetQueryStatisticsError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetQueryStatisticsAsResult(new GetQueryStatisticsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetQueryStatisticsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidInputException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetQueryStatisticsOperationRequest](src/AmazonLakeFormation/Requests/Operations/GetQueryStatisticsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetQueryStatisticsResponse](src/AmazonLakeFormation/Models/GetQueryStatisticsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[GetQueryStatisticsError](src/AmazonLakeFormation/Errors/GetQueryStatisticsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetQueryStatisticsResponse, GetQueryStatisticsError&gt;&gt; GetQueryStatisticsAsResult(GetQueryStatisticsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRlsPolicyResponse&gt; GetRlsPolicy(GetRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the definition of a row-level security policy, including its attachment columns and filter expression.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetRlsPolicy(new GetRlsPolicyOperationRequest());
    // TODO: Handle 'response' of type GetRlsPolicyResponse
}
catch (ApiException<GetRlsPolicyError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetRlsPolicyAsResult(new GetRlsPolicyOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetRlsPolicyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRlsPolicyOperationRequest](src/AmazonLakeFormation/Requests/Operations/GetRlsPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRlsPolicyResponse](src/AmazonLakeFormation/Models/GetRlsPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[GetRlsPolicyError](src/AmazonLakeFormation/Errors/GetRlsPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetRlsPolicyResponse, GetRlsPolicyError&gt;&gt; GetRlsPolicyAsResult(GetRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetResourceLfTagsResponse&gt; GetResourceLfTags(GetResourceLfTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the LF-tags applied to a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetResourceLfTags(new GetResourceLfTagsOperationRequest());
    // TODO: Handle 'response' of type GetResourceLfTagsResponse
}
catch (ApiException<GetResourceLfTagsError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetResourceLfTagsAsResult(new GetResourceLfTagsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetResourceLfTagsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourceLfTagsOperationRequest](src/AmazonLakeFormation/Requests/Operations/GetResourceLfTagsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetResourceLfTagsResponse](src/AmazonLakeFormation/Models/GetResourceLfTagsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[GetResourceLfTagsError](src/AmazonLakeFormation/Errors/GetResourceLfTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetResourceLfTagsResponse, GetResourceLfTagsError&gt;&gt; GetResourceLfTagsAsResult(GetResourceLfTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTableObjectsResponse&gt; GetTableObjects(GetTableObjectsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the set of Amazon S3 objects that make up the specified governed table. A transaction ID or timestamp can be specified for time-travel queries.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetTableObjects(new GetTableObjectsOperationRequest());
    // TODO: Handle 'response' of type GetTableObjectsResponse
}
catch (ApiException<GetTableObjectsError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetTableObjectsAsResult(new GetTableObjectsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetTableObjectsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTableObjectsOperationRequest](src/AmazonLakeFormation/Requests/Operations/GetTableObjectsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTableObjectsResponse](src/AmazonLakeFormation/Models/GetTableObjectsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[GetTableObjectsError](src/AmazonLakeFormation/Errors/GetTableObjectsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetTableObjectsResponse, GetTableObjectsError&gt;&gt; GetTableObjectsAsResult(GetTableObjectsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTemporaryDataLocationCredentialsResponse&gt; GetTemporaryDataLocationCredentials(GetTemporaryDataLocationCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows a user or application in a secure environment to access data in a specific Amazon S3 location registered with Lake Formation by providing temporary scoped credentials that are limited to the requested data location and the caller's authorized access level. GetDataAccess is logged in CloudTrail whenever a principal requests temporary data location credentials to access data in a data lake location that is registered with Lake Formation. The API operation returns an error in the following scenarios: The data location is not registered with Lake Formation. No Glue table is associated with the data location. The caller doesn't have required permissions on the associated table. The caller must have SELECT or SUPER permissions on the associated table, and credential vending for full table access must be enabled in the data lake settings. For more information, see Application integration for full table access. The data location is in a different Amazon Web Services Region. Lake Formation doesn't support cross-Region access when vending credentials for a data location. Lake Formation only supports Amazon S3 paths registered within the same Region as the API call.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetTemporaryDataLocationCredentials(
        new GetTemporaryDataLocationCredentialsOperationRequest());
    // TODO: Handle 'response' of type GetTemporaryDataLocationCredentialsResponse
}
catch (ApiException<GetTemporaryDataLocationCredentialsError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetTemporaryDataLocationCredentialsAsResult(
    new GetTemporaryDataLocationCredentialsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetTemporaryDataLocationCredentialsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConflictException(out var payload))
    {
        // TODO: Handle 'payload' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTemporaryDataLocationCredentialsOperationRequest](src/AmazonLakeFormation/Requests/Operations/GetTemporaryDataLocationCredentialsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTemporaryDataLocationCredentialsResponse](src/AmazonLakeFormation/Models/GetTemporaryDataLocationCredentialsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[GetTemporaryDataLocationCredentialsError](src/AmazonLakeFormation/Errors/GetTemporaryDataLocationCredentialsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetTemporaryDataLocationCredentialsResponse, GetTemporaryDataLocationCredentialsError&gt;&gt; GetTemporaryDataLocationCredentialsAsResult(GetTemporaryDataLocationCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTemporaryGlueFunctionCredentialsResponse&gt; GetTemporaryGlueFunctionCredentials(GetTemporaryGlueFunctionCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns temporary credentials that you can use to download the artifacts of a user-defined function whose GovernanceMode is LAKE_FORMATION. Lake Formation assumes the role that you registered for the function's ArtifactLocation. The credentials have read-only access to that location in Amazon S3. To use this operation, you must have the EXECUTE permission on the function.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetTemporaryGlueFunctionCredentials(
        new GetTemporaryGlueFunctionCredentialsOperationRequest());
    // TODO: Handle 'response' of type GetTemporaryGlueFunctionCredentialsResponse
}
catch (ApiException<GetTemporaryGlueFunctionCredentialsError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetTemporaryGlueFunctionCredentialsAsResult(
    new GetTemporaryGlueFunctionCredentialsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetTemporaryGlueFunctionCredentialsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTemporaryGlueFunctionCredentialsOperationRequest](src/AmazonLakeFormation/Requests/Operations/GetTemporaryGlueFunctionCredentialsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTemporaryGlueFunctionCredentialsResponse](src/AmazonLakeFormation/Models/GetTemporaryGlueFunctionCredentialsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[GetTemporaryGlueFunctionCredentialsError](src/AmazonLakeFormation/Errors/GetTemporaryGlueFunctionCredentialsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetTemporaryGlueFunctionCredentialsResponse, GetTemporaryGlueFunctionCredentialsError&gt;&gt; GetTemporaryGlueFunctionCredentialsAsResult(GetTemporaryGlueFunctionCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTemporaryGluePartitionCredentialsResponse&gt; GetTemporaryGluePartitionCredentials(GetTemporaryGluePartitionCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API is identical to GetTemporaryTableCredentials except that this is used when the target Data Catalog resource is of type Partition. Lake Formation restricts the permission of the vended credentials with the same scope down policy which restricts access to a single Amazon S3 prefix.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetTemporaryGluePartitionCredentials(
        new GetTemporaryGluePartitionCredentialsOperationRequest());
    // TODO: Handle 'response' of type GetTemporaryGluePartitionCredentialsResponse
}
catch (ApiException<GetTemporaryGluePartitionCredentialsError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetTemporaryGluePartitionCredentialsAsResult(
    new GetTemporaryGluePartitionCredentialsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetTemporaryGluePartitionCredentialsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTemporaryGluePartitionCredentialsOperationRequest](src/AmazonLakeFormation/Requests/Operations/GetTemporaryGluePartitionCredentialsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTemporaryGluePartitionCredentialsResponse](src/AmazonLakeFormation/Models/GetTemporaryGluePartitionCredentialsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[GetTemporaryGluePartitionCredentialsError](src/AmazonLakeFormation/Errors/GetTemporaryGluePartitionCredentialsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetTemporaryGluePartitionCredentialsResponse, GetTemporaryGluePartitionCredentialsError&gt;&gt; GetTemporaryGluePartitionCredentialsAsResult(GetTemporaryGluePartitionCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTemporaryGlueTableCredentialsResponse&gt; GetTemporaryGlueTableCredentials(GetTemporaryGlueTableCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows a caller in a secure environment to assume a role with permission to access Amazon S3. In order to vend such credentials, Lake Formation assumes the role associated with a registered location, for example an Amazon S3 bucket, with a scope down policy which restricts the access to a single prefix. To call this API, the role that the service assumes must have lakeformation:GetDataAccess permission on the resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetTemporaryGlueTableCredentials(
        new GetTemporaryGlueTableCredentialsOperationRequest());
    // TODO: Handle 'response' of type GetTemporaryGlueTableCredentialsResponse
}
catch (ApiException<GetTemporaryGlueTableCredentialsError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetTemporaryGlueTableCredentialsAsResult(
    new GetTemporaryGlueTableCredentialsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetTemporaryGlueTableCredentialsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTemporaryGlueTableCredentialsOperationRequest](src/AmazonLakeFormation/Requests/Operations/GetTemporaryGlueTableCredentialsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTemporaryGlueTableCredentialsResponse](src/AmazonLakeFormation/Models/GetTemporaryGlueTableCredentialsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[GetTemporaryGlueTableCredentialsError](src/AmazonLakeFormation/Errors/GetTemporaryGlueTableCredentialsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetTemporaryGlueTableCredentialsResponse, GetTemporaryGlueTableCredentialsError&gt;&gt; GetTemporaryGlueTableCredentialsAsResult(GetTemporaryGlueTableCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetWorkUnitResultsResponse&gt; GetWorkUnitResults(GetWorkUnitResultsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the work units resulting from the query. Work units can be executed in any order and in parallel.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetWorkUnitResults(new GetWorkUnitResultsOperationRequest());
    // TODO: Handle 'response' of type GetWorkUnitResultsResponse
}
catch (ApiException<GetWorkUnitResultsError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetWorkUnitResultsAsResult(new GetWorkUnitResultsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetWorkUnitResultsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidInputException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWorkUnitResultsOperationRequest](src/AmazonLakeFormation/Requests/Operations/GetWorkUnitResultsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWorkUnitResultsResponse](src/AmazonLakeFormation/Models/GetWorkUnitResultsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[GetWorkUnitResultsError](src/AmazonLakeFormation/Errors/GetWorkUnitResultsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetWorkUnitResultsResponse, GetWorkUnitResultsError&gt;&gt; GetWorkUnitResultsAsResult(GetWorkUnitResultsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetWorkUnitsResponse&gt; GetWorkUnits(GetWorkUnitsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the work units generated by the StartQueryPlanning operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetWorkUnits(new GetWorkUnitsOperationRequest());
    // TODO: Handle 'response' of type GetWorkUnitsResponse
}
catch (ApiException<GetWorkUnitsError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetWorkUnitsAsResult(new GetWorkUnitsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetWorkUnitsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidInputException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWorkUnitsOperationRequest](src/AmazonLakeFormation/Requests/Operations/GetWorkUnitsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWorkUnitsResponse](src/AmazonLakeFormation/Models/GetWorkUnitsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[GetWorkUnitsError](src/AmazonLakeFormation/Errors/GetWorkUnitsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetWorkUnitsResponse, GetWorkUnitsError&gt;&gt; GetWorkUnitsAsResult(GetWorkUnitsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDataCellsFilterResponse&gt; ListDataCellsFilter(ListDataCellsFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the data cell filters on a table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListDataCellsFilter(new ListDataCellsFilterOperationRequest());
    // TODO: Handle 'response' of type ListDataCellsFilterResponse
}
catch (ApiException<ListDataCellsFilterError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListDataCellsFilterAsResult(new ListDataCellsFilterOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDataCellsFilterResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidInputException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataCellsFilterOperationRequest](src/AmazonLakeFormation/Requests/Operations/ListDataCellsFilterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDataCellsFilterResponse](src/AmazonLakeFormation/Models/ListDataCellsFilterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[ListDataCellsFilterError](src/AmazonLakeFormation/Errors/ListDataCellsFilterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDataCellsFilterResponse, ListDataCellsFilterError&gt;&gt; ListDataCellsFilterAsResult(ListDataCellsFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListLfTagExpressionsResponse&gt; ListLfTagExpressions(ListLfTagExpressionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the LF-Tag expressions in caller’s account filtered based on caller's permissions. Data Lake and read only admins implicitly can see all tag expressions in their account, else caller needs DESCRIBE permissions on tag expression.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListLfTagExpressions(new ListLfTagExpressionsOperationRequest());
    // TODO: Handle 'response' of type ListLfTagExpressionsResponse
}
catch (ApiException<ListLfTagExpressionsError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListLfTagExpressionsAsResult(new ListLfTagExpressionsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListLfTagExpressionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLfTagExpressionsOperationRequest](src/AmazonLakeFormation/Requests/Operations/ListLfTagExpressionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListLfTagExpressionsResponse](src/AmazonLakeFormation/Models/ListLfTagExpressionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[ListLfTagExpressionsError](src/AmazonLakeFormation/Errors/ListLfTagExpressionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListLfTagExpressionsResponse, ListLfTagExpressionsError&gt;&gt; ListLfTagExpressionsAsResult(ListLfTagExpressionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListLfTagsResponse&gt; ListLfTags(ListLfTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists LF-tags that the requester has permission to view.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListLfTags(new ListLfTagsOperationRequest());
    // TODO: Handle 'response' of type ListLfTagsResponse
}
catch (ApiException<ListLfTagsError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListLfTagsAsResult(new ListLfTagsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListLfTagsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLfTagsOperationRequest](src/AmazonLakeFormation/Requests/Operations/ListLfTagsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListLfTagsResponse](src/AmazonLakeFormation/Models/ListLfTagsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[ListLfTagsError](src/AmazonLakeFormation/Errors/ListLfTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListLfTagsResponse, ListLfTagsError&gt;&gt; ListLfTagsAsResult(ListLfTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListLakeFormationOptInsResponse&gt; ListLakeFormationOptIns(ListLakeFormationOptInsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve the current list of resources and principals that are opt in to enforce Lake Formation permissions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListLakeFormationOptIns(new ListLakeFormationOptInsOperationRequest());
    // TODO: Handle 'response' of type ListLakeFormationOptInsResponse
}
catch (ApiException<ListLakeFormationOptInsError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListLakeFormationOptInsAsResult(new ListLakeFormationOptInsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListLakeFormationOptInsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidInputException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLakeFormationOptInsOperationRequest](src/AmazonLakeFormation/Requests/Operations/ListLakeFormationOptInsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListLakeFormationOptInsResponse](src/AmazonLakeFormation/Models/ListLakeFormationOptInsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[ListLakeFormationOptInsError](src/AmazonLakeFormation/Errors/ListLakeFormationOptInsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListLakeFormationOptInsResponse, ListLakeFormationOptInsError&gt;&gt; ListLakeFormationOptInsAsResult(ListLakeFormationOptInsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRlsPoliciesResponse&gt; ListRlsPolicies(ListRlsPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the row-level security policies in the Data Catalog.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListRlsPolicies(new ListRlsPoliciesOperationRequest());
    // TODO: Handle 'response' of type ListRlsPoliciesResponse
}
catch (ApiException<ListRlsPoliciesError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListRlsPoliciesAsResult(new ListRlsPoliciesOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListRlsPoliciesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRlsPoliciesOperationRequest](src/AmazonLakeFormation/Requests/Operations/ListRlsPoliciesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRlsPoliciesResponse](src/AmazonLakeFormation/Models/ListRlsPoliciesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[ListRlsPoliciesError](src/AmazonLakeFormation/Errors/ListRlsPoliciesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListRlsPoliciesResponse, ListRlsPoliciesError&gt;&gt; ListRlsPoliciesAsResult(ListRlsPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRlsPolicyAttachmentsResponse&gt; ListRlsPolicyAttachments(ListRlsPolicyAttachmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the row-level security policy attachments in the Data Catalog. You can filter the results by resource, principal, or policy name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListRlsPolicyAttachments(new ListRlsPolicyAttachmentsOperationRequest());
    // TODO: Handle 'response' of type ListRlsPolicyAttachmentsResponse
}
catch (ApiException<ListRlsPolicyAttachmentsError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListRlsPolicyAttachmentsAsResult(new ListRlsPolicyAttachmentsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListRlsPolicyAttachmentsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRlsPolicyAttachmentsOperationRequest](src/AmazonLakeFormation/Requests/Operations/ListRlsPolicyAttachmentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRlsPolicyAttachmentsResponse](src/AmazonLakeFormation/Models/ListRlsPolicyAttachmentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[ListRlsPolicyAttachmentsError](src/AmazonLakeFormation/Errors/ListRlsPolicyAttachmentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListRlsPolicyAttachmentsResponse, ListRlsPolicyAttachmentsError&gt;&gt; ListRlsPolicyAttachmentsAsResult(ListRlsPolicyAttachmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTableStorageOptimizersResponse&gt; ListTableStorageOptimizers(ListTableStorageOptimizersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the configuration of all storage optimizers associated with a specified table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListTableStorageOptimizers(new ListTableStorageOptimizersOperationRequest());
    // TODO: Handle 'response' of type ListTableStorageOptimizersResponse
}
catch (ApiException<ListTableStorageOptimizersError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListTableStorageOptimizersAsResult(
    new ListTableStorageOptimizersOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTableStorageOptimizersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTableStorageOptimizersOperationRequest](src/AmazonLakeFormation/Requests/Operations/ListTableStorageOptimizersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTableStorageOptimizersResponse](src/AmazonLakeFormation/Models/ListTableStorageOptimizersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[ListTableStorageOptimizersError](src/AmazonLakeFormation/Errors/ListTableStorageOptimizersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTableStorageOptimizersResponse, ListTableStorageOptimizersError&gt;&gt; ListTableStorageOptimizersAsResult(ListTableStorageOptimizersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTransactionsResponse&gt; ListTransactions(ListTransactionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns metadata about transactions and their status. To prevent the response from growing indefinitely, only uncommitted transactions and those available for time-travel queries are returned. This operation can help you identify uncommitted transactions or to get information about transactions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListTransactions(new ListTransactionsOperationRequest());
    // TODO: Handle 'response' of type ListTransactionsResponse
}
catch (ApiException<ListTransactionsError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListTransactionsAsResult(new ListTransactionsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTransactionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidInputException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTransactionsOperationRequest](src/AmazonLakeFormation/Requests/Operations/ListTransactionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTransactionsResponse](src/AmazonLakeFormation/Models/ListTransactionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[ListTransactionsError](src/AmazonLakeFormation/Errors/ListTransactionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTransactionsResponse, ListTransactionsError&gt;&gt; ListTransactionsAsResult(ListTransactionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; PutDataLakeSettings(PutDataLakeSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the list of data lake administrators who have admin privileges on all resources managed by Lake Formation. For more information on admin privileges, see Granting Lake Formation Permissions. This API replaces the current list of data lake admins with the new list being passed. To add an admin, fetch the current list and add the new admin to that list and pass that list in this API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PutDataLakeSettings(new PutDataLakeSettingsOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<PutDataLakeSettingsError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutDataLakeSettingsAsResult(new PutDataLakeSettingsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidInputException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutDataLakeSettingsOperationRequest](src/AmazonLakeFormation/Requests/Operations/PutDataLakeSettingsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[PutDataLakeSettingsError](src/AmazonLakeFormation/Errors/PutDataLakeSettingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, PutDataLakeSettingsError&gt;&gt; PutDataLakeSettingsAsResult(PutDataLakeSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemoveLfTagsFromResourceResponse&gt; RemoveLfTagsFromResource(RemoveLfTagsFromResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes an LF-tag from the resource. Only database, table, or tableWithColumns resource are allowed. To tag columns, use the column inclusion list in tableWithColumns to specify column input.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RemoveLfTagsFromResource(new RemoveLfTagsFromResourceOperationRequest());
    // TODO: Handle 'response' of type RemoveLfTagsFromResourceResponse
}
catch (ApiException<RemoveLfTagsFromResourceError> ex)
{
    if (ex.Error.TryGetConcurrentModificationException(out var error))
    {
        // TODO: Handle 'error' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RemoveLfTagsFromResourceAsResult(new RemoveLfTagsFromResourceOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RemoveLfTagsFromResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConcurrentModificationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveLfTagsFromResourceOperationRequest](src/AmazonLakeFormation/Requests/Operations/RemoveLfTagsFromResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemoveLfTagsFromResourceResponse](src/AmazonLakeFormation/Models/RemoveLfTagsFromResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[RemoveLfTagsFromResourceError](src/AmazonLakeFormation/Errors/RemoveLfTagsFromResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RemoveLfTagsFromResourceResponse, RemoveLfTagsFromResourceError&gt;&gt; RemoveLfTagsFromResourceAsResult(RemoveLfTagsFromResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SearchDatabasesByLfTagsResponse&gt; SearchDatabasesByLfTags(SearchDatabasesByLfTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation allows a search on DATABASE resources by TagCondition. This operation is used by admins who want to grant user permissions on certain TagConditions. Before making a grant, the admin can use SearchDatabasesByTags to find all resources where the given TagConditions are valid to verify whether the returned resources can be shared.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.SearchDatabasesByLfTags(new SearchDatabasesByLfTagsOperationRequest());
    // TODO: Handle 'response' of type SearchDatabasesByLfTagsResponse
}
catch (ApiException<SearchDatabasesByLfTagsError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SearchDatabasesByLfTagsAsResult(new SearchDatabasesByLfTagsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SearchDatabasesByLfTagsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchDatabasesByLfTagsOperationRequest](src/AmazonLakeFormation/Requests/Operations/SearchDatabasesByLfTagsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchDatabasesByLfTagsResponse](src/AmazonLakeFormation/Models/SearchDatabasesByLfTagsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[SearchDatabasesByLfTagsError](src/AmazonLakeFormation/Errors/SearchDatabasesByLfTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SearchDatabasesByLfTagsResponse, SearchDatabasesByLfTagsError&gt;&gt; SearchDatabasesByLfTagsAsResult(SearchDatabasesByLfTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SearchTablesByLfTagsResponse&gt; SearchTablesByLfTags(SearchTablesByLfTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation allows a search on TABLE resources by LFTags. This will be used by admins who want to grant user permissions on certain LF-tags. Before making a grant, the admin can use SearchTablesByLFTags to find all resources where the given LFTags are valid to verify whether the returned resources can be shared.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.SearchTablesByLfTags(new SearchTablesByLfTagsOperationRequest());
    // TODO: Handle 'response' of type SearchTablesByLfTagsResponse
}
catch (ApiException<SearchTablesByLfTagsError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SearchTablesByLfTagsAsResult(new SearchTablesByLfTagsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SearchTablesByLfTagsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchTablesByLfTagsOperationRequest](src/AmazonLakeFormation/Requests/Operations/SearchTablesByLfTagsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchTablesByLfTagsResponse](src/AmazonLakeFormation/Models/SearchTablesByLfTagsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[SearchTablesByLfTagsError](src/AmazonLakeFormation/Errors/SearchTablesByLfTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SearchTablesByLfTagsResponse, SearchTablesByLfTagsError&gt;&gt; SearchTablesByLfTagsAsResult(SearchTablesByLfTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartQueryPlanningResponse&gt; StartQueryPlanning(StartQueryPlanningOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submits a request to process a query statement. This operation generates work units that can be retrieved with the GetWorkUnits operation as soon as the query state is WORKUNITS_AVAILABLE or FINISHED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartQueryPlanning(new StartQueryPlanningOperationRequest());
    // TODO: Handle 'response' of type StartQueryPlanningResponse
}
catch (ApiException<StartQueryPlanningError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartQueryPlanningAsResult(new StartQueryPlanningOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartQueryPlanningResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidInputException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartQueryPlanningOperationRequest](src/AmazonLakeFormation/Requests/Operations/StartQueryPlanningOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartQueryPlanningResponse](src/AmazonLakeFormation/Models/StartQueryPlanningResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[StartQueryPlanningError](src/AmazonLakeFormation/Errors/StartQueryPlanningError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartQueryPlanningResponse, StartQueryPlanningError&gt;&gt; StartQueryPlanningAsResult(StartQueryPlanningOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartTransactionResponse&gt; StartTransaction(StartTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a new transaction and returns its transaction ID. Transaction IDs are opaque objects that you can use to identify a transaction.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartTransaction(new StartTransactionOperationRequest());
    // TODO: Handle 'response' of type StartTransactionResponse
}
catch (ApiException<StartTransactionError> ex)
{
    if (ex.Error.TryGetOperationTimeoutException(out var error))
    {
        // TODO: Handle 'error' of type OperationTimeoutException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartTransactionAsResult(new StartTransactionOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartTransactionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetOperationTimeoutException(out var payload))
    {
        // TODO: Handle 'payload' of type OperationTimeoutException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartTransactionOperationRequest](src/AmazonLakeFormation/Requests/Operations/StartTransactionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartTransactionResponse](src/AmazonLakeFormation/Models/StartTransactionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[StartTransactionError](src/AmazonLakeFormation/Errors/StartTransactionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartTransactionResponse, StartTransactionError&gt;&gt; StartTransactionAsResult(StartTransactionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateDataCellsFilter(UpdateDataCellsFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a data cell filter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateDataCellsFilter(new UpdateDataCellsFilterOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateDataCellsFilterError> ex)
{
    if (ex.Error.TryGetConcurrentModificationException(out var error))
    {
        // TODO: Handle 'error' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateDataCellsFilterAsResult(new UpdateDataCellsFilterOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConcurrentModificationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDataCellsFilterOperationRequest](src/AmazonLakeFormation/Requests/Operations/UpdateDataCellsFilterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[UpdateDataCellsFilterError](src/AmazonLakeFormation/Errors/UpdateDataCellsFilterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateDataCellsFilterError&gt;&gt; UpdateDataCellsFilterAsResult(UpdateDataCellsFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateLfTag(UpdateLfTagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the list of possible values for the specified LF-tag key. If the LF-tag does not exist, the operation throws an EntityNotFoundException. The values in the delete key values will be deleted from list of possible values. If any value in the delete key values is attached to a resource, then API errors out with a 400 Exception - "Update not allowed". Untag the attribute before deleting the LF-tag key's value.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateLfTag(new UpdateLfTagOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateLfTagError> ex)
{
    if (ex.Error.TryGetConcurrentModificationException(out var error))
    {
        // TODO: Handle 'error' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateLfTagAsResult(new UpdateLfTagOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConcurrentModificationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLfTagOperationRequest](src/AmazonLakeFormation/Requests/Operations/UpdateLfTagOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[UpdateLfTagError](src/AmazonLakeFormation/Errors/UpdateLfTagError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateLfTagError&gt;&gt; UpdateLfTagAsResult(UpdateLfTagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateLfTagExpression(UpdateLfTagExpressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the name of the LF-Tag expression to the new description and expression body provided. Updating a LF-Tag expression immediately changes the permission boundaries of all existing LFTagPolicy permission grants that reference the given LF-Tag expression.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateLfTagExpression(new UpdateLfTagExpressionOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateLfTagExpressionError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateLfTagExpressionAsResult(new UpdateLfTagExpressionOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLfTagExpressionOperationRequest](src/AmazonLakeFormation/Requests/Operations/UpdateLfTagExpressionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[UpdateLfTagExpressionError](src/AmazonLakeFormation/Errors/UpdateLfTagExpressionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateLfTagExpressionError&gt;&gt; UpdateLfTagExpressionAsResult(UpdateLfTagExpressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateLakeFormationIdentityCenterConfiguration(UpdateLakeFormationIdentityCenterConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the IAM Identity Center connection parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateLakeFormationIdentityCenterConfiguration(
        new UpdateLakeFormationIdentityCenterConfigurationOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateLakeFormationIdentityCenterConfigurationError> ex)
{
    if (ex.Error.TryGetConcurrentModificationException(out var error))
    {
        // TODO: Handle 'error' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateLakeFormationIdentityCenterConfigurationAsResult(
    new UpdateLakeFormationIdentityCenterConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConcurrentModificationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLakeFormationIdentityCenterConfigurationOperationRequest](src/AmazonLakeFormation/Requests/Operations/UpdateLakeFormationIdentityCenterConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[UpdateLakeFormationIdentityCenterConfigurationError](src/AmazonLakeFormation/Errors/UpdateLakeFormationIdentityCenterConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateLakeFormationIdentityCenterConfigurationError&gt;&gt; UpdateLakeFormationIdentityCenterConfigurationAsResult(UpdateLakeFormationIdentityCenterConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateRlsPolicy(UpdateRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the filter expression of an existing row-level security policy. The change applies to all attachments of the policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateRlsPolicy(new UpdateRlsPolicyOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateRlsPolicyError> ex)
{
    if (ex.Error.TryGetConcurrentModificationException(out var error))
    {
        // TODO: Handle 'error' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateRlsPolicyAsResult(new UpdateRlsPolicyOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConcurrentModificationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRlsPolicyOperationRequest](src/AmazonLakeFormation/Requests/Operations/UpdateRlsPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[UpdateRlsPolicyError](src/AmazonLakeFormation/Errors/UpdateRlsPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateRlsPolicyError&gt;&gt; UpdateRlsPolicyAsResult(UpdateRlsPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateResource(UpdateResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the data access role used for vending access to the given (registered) resource in Lake Formation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateResource(new UpdateResourceOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateResourceError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateResourceAsResult(new UpdateResourceOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateResourceOperationRequest](src/AmazonLakeFormation/Requests/Operations/UpdateResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[UpdateResourceError](src/AmazonLakeFormation/Errors/UpdateResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateResourceError&gt;&gt; UpdateResourceAsResult(UpdateResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateTableObjects(UpdateTableObjectsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the manifest of Amazon S3 objects that make up the specified governed table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateTableObjects(new UpdateTableObjectsOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateTableObjectsError> ex)
{
    if (ex.Error.TryGetConcurrentModificationException(out var error))
    {
        // TODO: Handle 'error' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateTableObjectsAsResult(new UpdateTableObjectsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConcurrentModificationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTableObjectsOperationRequest](src/AmazonLakeFormation/Requests/Operations/UpdateTableObjectsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[UpdateTableObjectsError](src/AmazonLakeFormation/Errors/UpdateTableObjectsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateTableObjectsError&gt;&gt; UpdateTableObjectsAsResult(UpdateTableObjectsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateTableStorageOptimizerResponse&gt; UpdateTableStorageOptimizer(UpdateTableStorageOptimizerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration of the storage optimizers for a table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateTableStorageOptimizer(
        new UpdateTableStorageOptimizerOperationRequest());
    // TODO: Handle 'response' of type UpdateTableStorageOptimizerResponse
}
catch (ApiException<UpdateTableStorageOptimizerError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateTableStorageOptimizerAsResult(
    new UpdateTableStorageOptimizerOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateTableStorageOptimizerResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTableStorageOptimizerOperationRequest](src/AmazonLakeFormation/Requests/Operations/UpdateTableStorageOptimizerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateTableStorageOptimizerResponse](src/AmazonLakeFormation/Models/UpdateTableStorageOptimizerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[UpdateTableStorageOptimizerError](src/AmazonLakeFormation/Errors/UpdateTableStorageOptimizerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateTableStorageOptimizerResponse, UpdateTableStorageOptimizerError&gt;&gt; UpdateTableStorageOptimizerAsResult(UpdateTableStorageOptimizerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Resources

> Source: [Resources](src/AmazonLakeFormation/Api/Resources.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeregisterResource(DeregisterResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deregisters the resource as managed by the Data Catalog. When you deregister a path, Lake Formation removes the path from the inline policy attached to your service-linked role.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Resources.DeregisterResource(new DeregisterResourceOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeregisterResourceError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Resources.DeregisterResourceAsResult(new DeregisterResourceOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeregisterResourceOperationRequest](src/AmazonLakeFormation/Requests/Resources/DeregisterResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[DeregisterResourceError](src/AmazonLakeFormation/Errors/DeregisterResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeregisterResourceError&gt;&gt; DeregisterResourceAsResult(DeregisterResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeResourceResponse&gt; DescribeResource(DescribeResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the current data access role for the given resource registered in Lake Formation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Resources.DescribeResource(new DescribeResourceOperationRequest());
    // TODO: Handle 'response' of type DescribeResourceResponse
}
catch (ApiException<DescribeResourceError> ex)
{
    if (ex.Error.TryGetEntityNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Resources.DescribeResourceAsResult(new DescribeResourceOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEntityNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type EntityNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeResourceOperationRequest](src/AmazonLakeFormation/Requests/Resources/DescribeResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeResourceResponse](src/AmazonLakeFormation/Models/DescribeResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[DescribeResourceError](src/AmazonLakeFormation/Errors/DescribeResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeResourceResponse, DescribeResourceError&gt;&gt; DescribeResourceAsResult(DescribeResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GrantPermissions(GrantPermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Grants permissions to the principal to access metadata in the Data Catalog and data organized in underlying data storage such as Amazon S3. For information about permissions, see Security and Access Control to Metadata and Data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Resources.GrantPermissions(new GrantPermissionsOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GrantPermissionsError> ex)
{
    if (ex.Error.TryGetConcurrentModificationException(out var error))
    {
        // TODO: Handle 'error' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Resources.GrantPermissionsAsResult(new GrantPermissionsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConcurrentModificationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GrantPermissionsOperationRequest](src/AmazonLakeFormation/Requests/Resources/GrantPermissionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[GrantPermissionsError](src/AmazonLakeFormation/Errors/GrantPermissionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, GrantPermissionsError&gt;&gt; GrantPermissionsAsResult(GrantPermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPermissionsResponse&gt; ListPermissions(ListPermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the principal permissions on the resource, filtered by the permissions of the caller. For example, if you are granted an ALTER permission, you are able to see only the principal permissions for ALTER. This operation returns only those permissions that have been explicitly granted. If both Principal and Resource parameters are provided, the response returns effective permissions rather than the explicitly granted permissions. For information about permissions, see Security and Access Control to Metadata and Data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Resources.ListPermissions(new ListPermissionsOperationRequest());
    // TODO: Handle 'response' of type ListPermissionsResponse
}
catch (ApiException<ListPermissionsError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Resources.ListPermissionsAsResult(new ListPermissionsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListPermissionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidInputException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPermissionsOperationRequest](src/AmazonLakeFormation/Requests/Resources/ListPermissionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPermissionsResponse](src/AmazonLakeFormation/Models/ListPermissionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[ListPermissionsError](src/AmazonLakeFormation/Errors/ListPermissionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListPermissionsResponse, ListPermissionsError&gt;&gt; ListPermissionsAsResult(ListPermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListResourcesResponse&gt; ListResources(ListResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the resources registered to be managed by the Data Catalog.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Resources.ListResources(new ListResourcesOperationRequest());
    // TODO: Handle 'response' of type ListResourcesResponse
}
catch (ApiException<ListResourcesError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Resources.ListResourcesAsResult(new ListResourcesOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListResourcesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidInputException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListResourcesOperationRequest](src/AmazonLakeFormation/Requests/Resources/ListResourcesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListResourcesResponse](src/AmazonLakeFormation/Models/ListResourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[ListResourcesError](src/AmazonLakeFormation/Errors/ListResourcesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListResourcesResponse, ListResourcesError&gt;&gt; ListResourcesAsResult(ListResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RegisterResource(RegisterResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers the resource as managed by the Data Catalog. To add or update data, Lake Formation needs read/write access to the chosen data location. Choose a role that you know has permission to do this, or choose the AWSServiceRoleForLakeFormationDataAccess service-linked role. When you register the first Amazon S3 path, the service-linked role and a new inline policy are created on your behalf. Lake Formation adds the first path to the inline policy and attaches it to the service-linked role. When you register subsequent paths, Lake Formation adds the path to the existing policy. The following request registers a new location and gives Lake Formation permission to use the service-linked role to access that location. ResourceArn = arn:aws:s3:::my-bucket/ UseServiceLinkedRole = true If UseServiceLinkedRole is not set to true, you must provide or set the RoleArn: arn:aws:iam::12345:role/my-data-access-role

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Resources.RegisterResource(new RegisterResourceOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RegisterResourceError> ex)
{
    if (ex.Error.TryGetAlreadyExistsException(out var error))
    {
        // TODO: Handle 'error' of type AlreadyExistsException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Resources.RegisterResourceAsResult(new RegisterResourceOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAlreadyExistsException(out var payload))
    {
        // TODO: Handle 'payload' of type AlreadyExistsException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterResourceOperationRequest](src/AmazonLakeFormation/Requests/Resources/RegisterResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[RegisterResourceError](src/AmazonLakeFormation/Errors/RegisterResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, RegisterResourceError&gt;&gt; RegisterResourceAsResult(RegisterResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RevokePermissions(RevokePermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revokes permissions to the principal to access metadata in the Data Catalog and data organized in underlying data storage such as Amazon S3.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Resources.RevokePermissions(new RevokePermissionsOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RevokePermissionsError> ex)
{
    if (ex.Error.TryGetConcurrentModificationException(out var error))
    {
        // TODO: Handle 'error' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Resources.RevokePermissionsAsResult(new RevokePermissionsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConcurrentModificationException(out var payload))
    {
        // TODO: Handle 'payload' of type ConcurrentModificationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RevokePermissionsOperationRequest](src/AmazonLakeFormation/Requests/Resources/RevokePermissionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonLakeFormation/Core/Exceptions/ApiException.cs)&lt;[RevokePermissionsError](src/AmazonLakeFormation/Errors/RevokePermissionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, RevokePermissionsError&gt;&gt; RevokePermissionsAsResult(RevokePermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

