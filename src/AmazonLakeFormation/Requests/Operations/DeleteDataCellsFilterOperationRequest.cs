using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the DeleteDataCellsFilter operation.
/// </summary>
public sealed record DeleteDataCellsFilterOperationRequest
{
    public DeleteDataCellsFilterRequest? Body { get; init; }
}
