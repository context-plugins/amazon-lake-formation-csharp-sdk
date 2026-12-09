using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the GetResourceLfTags operation.
/// </summary>
public sealed record GetResourceLfTagsOperationRequest
{
    public GetResourceLfTagsRequest? Body { get; init; }
}
