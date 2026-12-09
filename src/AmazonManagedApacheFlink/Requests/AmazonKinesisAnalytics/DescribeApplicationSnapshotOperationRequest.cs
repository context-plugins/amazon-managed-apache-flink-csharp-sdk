using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the DescribeApplicationSnapshot operation.
/// </summary>
public sealed record DescribeApplicationSnapshotOperationRequest
{
    public required XAmzTargetDescribeApplicationSnapshot XAmzTarget { get; init; }
}
