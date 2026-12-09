using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the DeleteLfTag operation.
/// </summary>
public sealed record DeleteLfTagOperationRequest
{
    public DeleteLfTagRequest? Body { get; init; }
}
