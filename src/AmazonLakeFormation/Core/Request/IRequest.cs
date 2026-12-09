using System.Net.Http;

namespace AmazonLakeFormation.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
