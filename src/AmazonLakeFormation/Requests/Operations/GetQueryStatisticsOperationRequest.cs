using AmazonLakeFormation.Models;

namespace AmazonLakeFormation.Requests.Operations;

/// <summary>
/// The inputs of the GetQueryStatistics operation.
/// </summary>
public sealed record GetQueryStatisticsOperationRequest
{
    public GetQueryStatisticsRequest? Body { get; init; }
}
