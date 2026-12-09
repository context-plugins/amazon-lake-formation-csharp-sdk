using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the CreateLakeFormationIdentityCenterConfiguration operation.
/// </summary>
public sealed record CreateLakeFormationIdentityCenterConfigurationOperationRequest
{
    public CreateLakeFormationIdentityCenterConfigurationRequest? Body { get; init; }
}
