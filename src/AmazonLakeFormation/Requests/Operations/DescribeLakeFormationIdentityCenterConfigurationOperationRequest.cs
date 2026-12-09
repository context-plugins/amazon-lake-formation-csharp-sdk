using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the DescribeLakeFormationIdentityCenterConfiguration operation.
/// </summary>
public sealed record DescribeLakeFormationIdentityCenterConfigurationOperationRequest
{
    public DescribeLakeFormationIdentityCenterConfigurationRequest? Body { get; init; }
}
