using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the UpdateApplication operation.
/// </summary>
public sealed record UpdateApplicationOperationRequest
{
    public required XAmzTargetUpdateApplication XAmzTarget { get; init; }
}
