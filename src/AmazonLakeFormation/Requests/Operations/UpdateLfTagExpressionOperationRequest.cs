using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the UpdateLfTagExpression operation.
/// </summary>
public sealed record UpdateLfTagExpressionOperationRequest
{
    public UpdateLfTagExpressionRequest? Body { get; init; }
}
