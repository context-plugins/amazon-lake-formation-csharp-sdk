using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the UpdateTableStorageOptimizer operation.
/// </summary>
public sealed record UpdateTableStorageOptimizerOperationRequest
{
    public UpdateTableStorageOptimizerRequest? Body { get; init; }
}
