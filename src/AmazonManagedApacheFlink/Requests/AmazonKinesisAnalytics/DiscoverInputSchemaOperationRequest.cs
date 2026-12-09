using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the DiscoverInputSchema operation.
/// </summary>
public sealed record DiscoverInputSchemaOperationRequest
{
    public required XAmzTargetDiscoverInputSchema XAmzTarget { get; init; }
}
