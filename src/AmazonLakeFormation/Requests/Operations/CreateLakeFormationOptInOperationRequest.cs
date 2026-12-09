using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the CreateLakeFormationOptIn operation.
/// </summary>
public sealed record CreateLakeFormationOptInOperationRequest
{
    public CreateLakeFormationOptInRequest? Body { get; init; }
}
