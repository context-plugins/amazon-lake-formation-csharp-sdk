using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the AddLfTagsToResource operation.
/// </summary>
public sealed record AddLfTagsToResourceOperationRequest
{
    public AddLfTagsToResourceRequest? Body { get; init; }
}
