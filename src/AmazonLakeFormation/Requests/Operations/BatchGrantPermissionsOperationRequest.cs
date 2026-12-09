using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the BatchGrantPermissions operation.
/// </summary>
public sealed record BatchGrantPermissionsOperationRequest
{
    public BatchGrantPermissionsRequest? Body { get; init; }
}
