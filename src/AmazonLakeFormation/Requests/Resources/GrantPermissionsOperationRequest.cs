using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Resources;

/// <summary>
/// The inputs of the GrantPermissions operation.
/// </summary>
public sealed record GrantPermissionsOperationRequest
{
    public GrantPermissionsRequest? Body { get; init; }
}
