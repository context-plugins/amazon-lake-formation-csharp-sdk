using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the DeleteObjectsOnCancel operation.
/// </summary>
public sealed record DeleteObjectsOnCancelOperationRequest
{
    public DeleteObjectsOnCancelRequest? Body { get; init; }
}
