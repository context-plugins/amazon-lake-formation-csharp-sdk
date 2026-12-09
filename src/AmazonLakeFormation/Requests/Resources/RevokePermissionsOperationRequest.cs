using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Resources;

/// <summary>
/// The inputs of the RevokePermissions operation.
/// </summary>
public sealed record RevokePermissionsOperationRequest
{
    public RevokePermissionsRequest? Body { get; init; }
}
