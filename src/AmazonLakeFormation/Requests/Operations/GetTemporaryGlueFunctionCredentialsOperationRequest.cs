using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the GetTemporaryGlueFunctionCredentials operation.
/// </summary>
public sealed record GetTemporaryGlueFunctionCredentialsOperationRequest
{
    public GetTemporaryGlueFunctionCredentialsRequest? Body { get; init; }
}
