using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.Snapshot;

/// <summary>
/// The inputs of the ListSnapshots operation.
/// </summary>
public sealed record ListSnapshotsOperationRequest
{
    public required XAmzTargetListSnapshots XAmzTarget { get; init; }
}
