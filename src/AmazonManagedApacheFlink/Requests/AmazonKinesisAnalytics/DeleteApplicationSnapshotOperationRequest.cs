using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the DeleteApplicationSnapshot operation.
/// </summary>
public sealed record DeleteApplicationSnapshotOperationRequest
{
    public required XAmzTargetDeleteApplicationSnapshot XAmzTarget { get; init; }
}
