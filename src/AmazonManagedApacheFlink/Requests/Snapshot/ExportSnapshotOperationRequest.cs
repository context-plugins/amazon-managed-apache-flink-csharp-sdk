using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.Snapshot;

/// <summary>
/// The inputs of the ExportSnapshot operation.
/// </summary>
public sealed record ExportSnapshotOperationRequest
{
    public required XAmzTargetExportSnapshot XAmzTarget { get; init; }
}
