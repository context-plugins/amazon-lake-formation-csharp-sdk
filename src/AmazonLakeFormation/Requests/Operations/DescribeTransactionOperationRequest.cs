using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the DescribeTransaction operation.
/// </summary>
public sealed record DescribeTransactionOperationRequest
{
    public DescribeTransactionRequest? Body { get; init; }
}
