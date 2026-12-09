using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the CreateApplicationSnapshot operation.
/// </summary>
public sealed record CreateApplicationSnapshotOperationRequest
{
    public required XAmzTargetCreateApplicationSnapshot XAmzTarget { get; init; }
}
