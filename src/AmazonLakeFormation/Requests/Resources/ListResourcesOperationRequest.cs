using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Resources;

/// <summary>
/// The inputs of the ListResources operation.
/// </summary>
public sealed record ListResourcesOperationRequest
{
    public ListResourcesRequest? Body { get; init; }
}
