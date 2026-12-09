using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Resources;

/// <summary>
/// The inputs of the ListPermissions operation.
/// </summary>
public sealed record ListPermissionsOperationRequest
{
    public ListPermissionsRequest? Body { get; init; }
}
