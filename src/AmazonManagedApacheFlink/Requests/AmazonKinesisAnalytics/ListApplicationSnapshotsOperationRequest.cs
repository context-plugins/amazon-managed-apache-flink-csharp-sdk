using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the ListApplicationSnapshots operation.
/// </summary>
public sealed record ListApplicationSnapshotsOperationRequest
{
    public required XAmzTargetListApplicationSnapshots XAmzTarget { get; init; }
}
