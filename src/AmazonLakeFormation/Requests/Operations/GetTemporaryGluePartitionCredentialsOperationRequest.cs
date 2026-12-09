using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the GetTemporaryGluePartitionCredentials operation.
/// </summary>
public sealed record GetTemporaryGluePartitionCredentialsOperationRequest
{
    public GetTemporaryGluePartitionCredentialsRequest? Body { get; init; }
}
