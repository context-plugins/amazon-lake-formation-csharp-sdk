using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the UpdateRlsPolicy operation.
/// </summary>
public sealed record UpdateRlsPolicyOperationRequest
{
    public UpdateRlsPolicyRequest? Body { get; init; }
}
