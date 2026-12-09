using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Resources;

/// <summary>
/// The inputs of the DescribeResource operation.
/// </summary>
public sealed record DescribeResourceOperationRequest
{
    public DescribeResourceRequest? Body { get; init; }
}
