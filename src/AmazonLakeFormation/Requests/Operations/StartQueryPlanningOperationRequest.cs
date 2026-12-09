using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the StartQueryPlanning operation.
/// </summary>
public sealed record StartQueryPlanningOperationRequest
{
    public StartQueryPlanningRequest? Body { get; init; }
}
