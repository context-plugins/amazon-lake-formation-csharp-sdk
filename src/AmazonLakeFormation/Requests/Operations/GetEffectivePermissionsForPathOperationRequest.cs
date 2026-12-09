using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the GetEffectivePermissionsForPath operation.
/// </summary>
public sealed record GetEffectivePermissionsForPathOperationRequest
{
    public GetEffectivePermissionsForPathRequest? Body { get; init; }
}
