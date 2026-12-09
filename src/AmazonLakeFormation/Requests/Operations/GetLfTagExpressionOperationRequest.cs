using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the GetLfTagExpression operation.
/// </summary>
public sealed record GetLfTagExpressionOperationRequest
{
    public GetLfTagExpressionRequest? Body { get; init; }
}
