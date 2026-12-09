using System.Threading;
using System.Threading.Tasks;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
