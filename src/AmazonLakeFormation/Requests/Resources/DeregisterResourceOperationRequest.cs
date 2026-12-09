using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Resources;

/// <summary>
/// The inputs of the DeregisterResource operation.
/// </summary>
public sealed record DeregisterResourceOperationRequest
{
    public DeregisterResourceRequest? Body { get; init; }
}
