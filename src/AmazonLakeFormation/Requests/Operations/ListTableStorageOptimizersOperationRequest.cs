using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the ListTableStorageOptimizers operation.
/// </summary>
public sealed record ListTableStorageOptimizersOperationRequest
{
    public ListTableStorageOptimizersRequest? Body { get; init; }
}
