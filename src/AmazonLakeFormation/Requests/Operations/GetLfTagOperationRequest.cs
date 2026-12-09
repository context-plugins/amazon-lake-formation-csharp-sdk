using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the GetLfTag operation.
/// </summary>
public sealed record GetLfTagOperationRequest
{
    public GetLfTagRequest? Body { get; init; }
}
