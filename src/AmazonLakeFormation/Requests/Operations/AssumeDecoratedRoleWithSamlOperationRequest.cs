using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the AssumeDecoratedRoleWithSaml operation.
/// </summary>
public sealed record AssumeDecoratedRoleWithSamlOperationRequest
{
    public AssumeDecoratedRoleWithSamlRequest? Body { get; init; }
}
