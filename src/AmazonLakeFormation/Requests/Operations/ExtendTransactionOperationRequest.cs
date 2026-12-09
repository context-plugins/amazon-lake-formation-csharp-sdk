using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the ExtendTransaction operation.
/// </summary>
public sealed record ExtendTransactionOperationRequest
{
    public ExtendTransactionRequest? Body { get; init; }
}
