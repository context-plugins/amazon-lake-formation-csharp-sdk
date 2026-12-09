using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the CreateRlsPolicy operation.
/// </summary>
public sealed record CreateRlsPolicyOperationRequest
{
    public CreateRlsPolicyRequest? Body { get; init; }
}
