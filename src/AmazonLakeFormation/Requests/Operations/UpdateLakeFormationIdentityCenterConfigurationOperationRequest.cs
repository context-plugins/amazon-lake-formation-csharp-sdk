using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the UpdateLakeFormationIdentityCenterConfiguration operation.
/// </summary>
public sealed record UpdateLakeFormationIdentityCenterConfigurationOperationRequest
{
    public UpdateLakeFormationIdentityCenterConfigurationRequest? Body { get; init; }
}
