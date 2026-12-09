using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the AddApplicationInput operation.
/// </summary>
public sealed record AddApplicationInputOperationRequest
{
    public required XAmzTargetAddApplicationInput XAmzTarget { get; init; }
}
