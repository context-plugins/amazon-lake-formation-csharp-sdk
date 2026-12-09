using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the CreateLfTagExpression operation.
/// </summary>
public sealed record CreateLfTagExpressionOperationRequest
{
    public CreateLfTagExpressionRequest? Body { get; init; }
}
