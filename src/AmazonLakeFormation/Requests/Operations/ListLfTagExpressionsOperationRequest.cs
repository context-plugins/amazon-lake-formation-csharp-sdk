using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the ListLfTagExpressions operation.
/// </summary>
public sealed record ListLfTagExpressionsOperationRequest
{
    public ListLfTagExpressionsRequest? Body { get; init; }
}
