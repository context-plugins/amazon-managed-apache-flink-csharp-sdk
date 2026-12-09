using AmazonManagedApacheFlink.Core;
using AmazonManagedApacheFlink.Core.Authentication;
using AmazonManagedApacheFlink.Core.Authentication.ApiKey;

namespace AmazonManagedApacheFlink;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonManagedApacheFlinkClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_MANAGED_APACHE_FLINK_SIGV4"));
    }
}
