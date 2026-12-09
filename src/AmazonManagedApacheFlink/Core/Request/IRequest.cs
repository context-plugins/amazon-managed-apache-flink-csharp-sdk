using System.Net.Http;

namespace AmazonManagedApacheFlink.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
