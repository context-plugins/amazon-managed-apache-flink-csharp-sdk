using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the StartApplication operation.
/// </summary>
public sealed record StartApplicationOperationRequest
{
    public required XAmzTargetStartApplication XAmzTarget { get; init; }
}
