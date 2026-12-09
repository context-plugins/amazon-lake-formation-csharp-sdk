using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the ListRlsPolicies operation.
/// </summary>
public sealed record ListRlsPoliciesOperationRequest
{
    public ListRlsPoliciesRequest? Body { get; init; }
}
