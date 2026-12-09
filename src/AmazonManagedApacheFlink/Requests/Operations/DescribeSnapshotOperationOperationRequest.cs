using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.Operations;

/// <summary>
/// The inputs of the DescribeSnapshotOperation operation.
/// </summary>
public sealed record DescribeSnapshotOperationOperationRequest
{
    public required XAmzTargetDescribeSnapshotOperation XAmzTarget { get; init; }
}
