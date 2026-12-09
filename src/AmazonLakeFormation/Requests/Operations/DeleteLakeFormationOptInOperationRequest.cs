using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the DeleteLakeFormationOptIn operation.
/// </summary>
public sealed record DeleteLakeFormationOptInOperationRequest
{
    public DeleteLakeFormationOptInRequest? Body { get; init; }
}
