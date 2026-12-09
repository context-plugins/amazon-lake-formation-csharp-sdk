using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the GetDataCellsFilter operation.
/// </summary>
public sealed record GetDataCellsFilterOperationRequest
{
    public GetDataCellsFilterRequest? Body { get; init; }
}
