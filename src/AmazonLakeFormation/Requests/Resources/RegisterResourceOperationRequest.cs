using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Resources;

/// <summary>
/// The inputs of the RegisterResource operation.
/// </summary>
public sealed record RegisterResourceOperationRequest
{
    public RegisterResourceRequest? Body { get; init; }
}
