using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the GetWorkUnitResults operation.
/// </summary>
public sealed record GetWorkUnitResultsOperationRequest
{
    public GetWorkUnitResultsRequest? Body { get; init; }
}
