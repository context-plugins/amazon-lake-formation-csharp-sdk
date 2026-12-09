using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the ListRlsPolicyAttachments operation.
/// </summary>
public sealed record ListRlsPolicyAttachmentsOperationRequest
{
    public ListRlsPolicyAttachmentsRequest? Body { get; init; }
}
