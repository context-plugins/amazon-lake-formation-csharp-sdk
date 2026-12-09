using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the DeleteLakeFormationIdentityCenterConfiguration operation.
/// </summary>
public sealed record DeleteLakeFormationIdentityCenterConfigurationOperationRequest
{
    public DeleteLakeFormationIdentityCenterConfigurationRequest? Body { get; init; }
}
