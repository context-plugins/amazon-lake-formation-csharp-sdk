using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the GetGlueFunctionSessionContext operation.
/// </summary>
public sealed record GetGlueFunctionSessionContextOperationRequest
{
    public GetGlueFunctionSessionContextRequest? Body { get; init; }
}
