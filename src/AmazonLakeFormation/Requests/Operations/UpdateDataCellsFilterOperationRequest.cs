using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the UpdateDataCellsFilter operation.
/// </summary>
public sealed record UpdateDataCellsFilterOperationRequest
{
    public UpdateDataCellsFilterRequest? Body { get; init; }
}
