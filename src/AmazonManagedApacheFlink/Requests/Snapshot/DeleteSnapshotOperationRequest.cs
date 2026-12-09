using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.Snapshot;

/// <summary>
/// The inputs of the DeleteSnapshot operation.
/// </summary>
public sealed record DeleteSnapshotOperationRequest
{
    public required XAmzTargetDeleteSnapshot XAmzTarget { get; init; }
}
