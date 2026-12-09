using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the UpdateResource operation.
/// </summary>
public sealed record UpdateResourceOperationRequest
{
    public UpdateResourceRequest? Body { get; init; }
}
