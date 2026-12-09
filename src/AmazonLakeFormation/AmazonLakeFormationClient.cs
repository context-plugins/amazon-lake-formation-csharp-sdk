using System.Net.Http;
using AmazonLakeFormation.Api;
using AmazonLakeFormation.Core;
using AmazonLakeFormation.Core.Configuration;
using AmazonLakeFormation.Core.Logging;
using AmazonLakeFormation.Core.Models;

namespace AmazonLakeFormation;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Lake Formation. 64 operation(s).
/// </summary>
public sealed class AmazonLakeFormationClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonLakeFormationClient(HttpClient httpClient, AmazonLakeFormationClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonLakeFormationClient/2017-03-31 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2017-03-31"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_LAKE_FORMATION_LOG"),
            "AmazonLakeFormationClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Resources Resources => field ??= new Resources(_rawClient, _server, _auth);
}
