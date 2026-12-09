using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the BatchRevokePermissions operation.
/// </summary>
public sealed record BatchRevokePermissionsOperationRequest
{
    public BatchRevokePermissionsRequest? Body { get; init; }
}
