using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the GetWorkUnits operation.
/// </summary>
public sealed record GetWorkUnitsOperationRequest
{
    public GetWorkUnitsRequest? Body { get; init; }
}
