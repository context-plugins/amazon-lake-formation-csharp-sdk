using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the GetTableObjects operation.
/// </summary>
public sealed record GetTableObjectsOperationRequest
{
    public GetTableObjectsRequest? Body { get; init; }
}
