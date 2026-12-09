using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the PutDataLakeSettings operation.
/// </summary>
public sealed record PutDataLakeSettingsOperationRequest
{
    public PutDataLakeSettingsRequest? Body { get; init; }
}
