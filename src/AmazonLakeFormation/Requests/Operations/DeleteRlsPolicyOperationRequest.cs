using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the DeleteRlsPolicy operation.
/// </summary>
public sealed record DeleteRlsPolicyOperationRequest
{
    public DeleteRlsPolicyRequest? Body { get; init; }
}
