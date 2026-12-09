using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the GetRlsPolicy operation.
/// </summary>
public sealed record GetRlsPolicyOperationRequest
{
    public GetRlsPolicyRequest? Body { get; init; }
}
