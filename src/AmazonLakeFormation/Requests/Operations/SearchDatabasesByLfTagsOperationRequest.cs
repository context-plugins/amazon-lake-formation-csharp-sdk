using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the SearchDatabasesByLfTags operation.
/// </summary>
public sealed record SearchDatabasesByLfTagsOperationRequest
{
    public SearchDatabasesByLfTagsRequest? Body { get; init; }
}
