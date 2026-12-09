using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the CreateDataCellsFilter operation.
/// </summary>
public sealed record CreateDataCellsFilterOperationRequest
{
    public CreateDataCellsFilterRequest? Body { get; init; }
}
