using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.Snapshot;

/// <summary>
/// The inputs of the ImportSnapshot operation.
/// </summary>
public sealed record ImportSnapshotOperationRequest
{
    public required XAmzTargetImportSnapshot XAmzTarget { get; init; }
}
