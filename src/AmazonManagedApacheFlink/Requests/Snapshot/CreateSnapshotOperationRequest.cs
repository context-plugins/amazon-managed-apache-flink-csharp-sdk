using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.Snapshot;

/// <summary>
/// The inputs of the CreateSnapshot operation.
/// </summary>
public sealed record CreateSnapshotOperationRequest
{
    public required XAmzTargetAmazonKinesisAnalyticsSnapshotApi XAmzTarget { get; init; }
}
