using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.Snapshot;

/// <summary>
/// The inputs of the DescribeSnapshot operation.
/// </summary>
public sealed record DescribeSnapshotRequest1
{
    public required XAmzTargetDescribeSnapshot XAmzTarget { get; init; }
}
