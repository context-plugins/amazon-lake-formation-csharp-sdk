using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the ListDataCellsFilter operation.
/// </summary>
public sealed record ListDataCellsFilterOperationRequest
{
    public ListDataCellsFilterRequest? Body { get; init; }
}
