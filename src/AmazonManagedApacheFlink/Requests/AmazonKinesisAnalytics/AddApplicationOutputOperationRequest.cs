using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the AddApplicationOutput operation.
/// </summary>
public sealed record AddApplicationOutputOperationRequest
{
    public required XAmzTargetAddApplicationOutput XAmzTarget { get; init; }
}
