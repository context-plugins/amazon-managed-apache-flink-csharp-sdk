using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.Operations;

/// <summary>
/// The inputs of the DiscoverInputSchema2 operation.
/// </summary>
public sealed record DiscoverInputSchema2Request
{
    public required XAmzTargetDiscoverInputSchema XAmzTarget { get; init; }
}
