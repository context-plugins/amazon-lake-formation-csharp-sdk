using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the StartTransaction operation.
/// </summary>
public sealed record StartTransactionOperationRequest
{
    public StartTransactionRequest? Body { get; init; }
}
