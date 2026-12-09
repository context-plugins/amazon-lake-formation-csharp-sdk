using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the CreateLfTag operation.
/// </summary>
public sealed record CreateLfTagRequest
{
    public LfTagKeyResource? Body { get; init; }
}
