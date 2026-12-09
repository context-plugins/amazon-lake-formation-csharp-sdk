using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the GetTemporaryGlueTableCredentials operation.
/// </summary>
public sealed record GetTemporaryGlueTableCredentialsOperationRequest
{
    public GetTemporaryGlueTableCredentialsRequest? Body { get; init; }
}
