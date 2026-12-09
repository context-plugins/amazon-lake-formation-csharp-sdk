using AmazonLakeFormation.Core;
using AmazonLakeFormation.Core.Authentication;
using AmazonLakeFormation.Core.Authentication.ApiKey;

namespace AmazonLakeFormation;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonLakeFormationClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_LAKE_FORMATION_SIGV4"));
    }
}
