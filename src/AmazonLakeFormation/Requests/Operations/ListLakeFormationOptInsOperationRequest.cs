using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the ListLakeFormationOptIns operation.
/// </summary>
public sealed record ListLakeFormationOptInsOperationRequest
{
    public ListLakeFormationOptInsRequest? Body { get; init; }
}
