using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the GetQueryState operation.
/// </summary>
public sealed record GetQueryStateOperationRequest
{
    public GetQueryStateRequest? Body { get; init; }
}
