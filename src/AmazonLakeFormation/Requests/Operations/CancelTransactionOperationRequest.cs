using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the CancelTransaction operation.
/// </summary>
public sealed record CancelTransactionOperationRequest
{
    public CancelTransactionRequest? Body { get; init; }
}
