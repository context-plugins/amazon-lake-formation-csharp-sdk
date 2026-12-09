using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the RemoveLfTagsFromResource operation.
/// </summary>
public sealed record RemoveLfTagsFromResourceOperationRequest
{
    public RemoveLfTagsFromResourceRequest? Body { get; init; }
}
