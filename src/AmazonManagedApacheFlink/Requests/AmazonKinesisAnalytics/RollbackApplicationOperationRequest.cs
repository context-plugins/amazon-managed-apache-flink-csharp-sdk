using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the RollbackApplication operation.
/// </summary>
public sealed record RollbackApplicationOperationRequest
{
    public required XAmzTargetRollbackApplication XAmzTarget { get; init; }
}
