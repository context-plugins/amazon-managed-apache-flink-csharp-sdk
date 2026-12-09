using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the StopApplication operation.
/// </summary>
public sealed record StopApplicationOperationRequest
{
    public required XAmzTargetStopApplication XAmzTarget { get; init; }
}
