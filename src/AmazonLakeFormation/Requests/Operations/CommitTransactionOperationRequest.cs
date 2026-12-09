using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the CommitTransaction operation.
/// </summary>
public sealed record CommitTransactionOperationRequest
{
    public CommitTransactionRequest? Body { get; init; }
}
