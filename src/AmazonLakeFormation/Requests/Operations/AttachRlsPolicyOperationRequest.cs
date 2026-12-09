using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the AttachRlsPolicy operation.
/// </summary>
public sealed record AttachRlsPolicyOperationRequest
{
    public AttachRlsPolicyRequest? Body { get; init; }
}
