using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the GetTemporaryDataLocationCredentials operation.
/// </summary>
public sealed record GetTemporaryDataLocationCredentialsOperationRequest
{
    public GetTemporaryDataLocationCredentialsRequest? Body { get; init; }
}
