using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the DetachRlsPolicy operation.
/// </summary>
public sealed record DetachRlsPolicyOperationRequest
{
    public DetachRlsPolicyRequest? Body { get; init; }
}
