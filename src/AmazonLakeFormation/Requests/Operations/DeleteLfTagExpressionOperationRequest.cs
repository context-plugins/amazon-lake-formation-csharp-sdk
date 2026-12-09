using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the DeleteLfTagExpression operation.
/// </summary>
public sealed record DeleteLfTagExpressionOperationRequest
{
    public DeleteLfTagExpressionRequest? Body { get; init; }
}
