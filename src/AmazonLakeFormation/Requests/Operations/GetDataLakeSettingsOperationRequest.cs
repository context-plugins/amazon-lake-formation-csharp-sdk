using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the GetDataLakeSettings operation.
/// </summary>
public sealed record GetDataLakeSettingsOperationRequest
{
    public GetDataLakeSettingsRequest? Body { get; init; }
}
