using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the ListLfTags operation.
/// </summary>
public sealed record ListLfTagsOperationRequest
{
    public ListLfTagsRequest? Body { get; init; }
}
