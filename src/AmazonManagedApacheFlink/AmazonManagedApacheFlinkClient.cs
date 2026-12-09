using System.Net.Http;
using AmazonManagedApacheFlink.Api;
using AmazonManagedApacheFlink.Core;
using AmazonManagedApacheFlink.Core.Configuration;
using AmazonManagedApacheFlink.Core.Logging;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon Kinesis Analytics. 31 operation(s).
/// </summary>
public sealed class AmazonManagedApacheFlinkClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonManagedApacheFlinkClient(HttpClient httpClient, AmazonManagedApacheFlinkClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonManagedApacheFlinkClient/2018-05-23 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2018-05-23"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_MANAGED_APACHE_FLINK_LOG"),
            "AmazonManagedApacheFlinkClient",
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

    public AmazonKinesisAnalytics AmazonKinesisAnalytics =>
        field ??= new AmazonKinesisAnalytics(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Snapshot Snapshot => field ??= new Snapshot(_rawClient, _server, _auth);
}
