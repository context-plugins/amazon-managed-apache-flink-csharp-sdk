using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.Operations;

/// <summary>
/// The inputs of the ListSnapshotOperations operation.
/// </summary>
public sealed record ListSnapshotOperationsOperationRequest
{
    public required XAmzTargetListSnapshotOperations XAmzTarget { get; init; }
}
