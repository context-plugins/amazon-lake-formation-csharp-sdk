using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the UpdateTableObjects operation.
/// </summary>
public sealed record UpdateTableObjectsOperationRequest
{
    public UpdateTableObjectsRequest? Body { get; init; }
}
