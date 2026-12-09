using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the SearchTablesByLfTags operation.
/// </summary>
public sealed record SearchTablesByLfTagsOperationRequest
{
    public SearchTablesByLfTagsRequest? Body { get; init; }
}
