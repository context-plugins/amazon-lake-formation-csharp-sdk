using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the UpdateLfTag operation.
/// </summary>
public sealed record UpdateLfTagOperationRequest
{
    public UpdateLfTagRequest? Body { get; init; }
}
