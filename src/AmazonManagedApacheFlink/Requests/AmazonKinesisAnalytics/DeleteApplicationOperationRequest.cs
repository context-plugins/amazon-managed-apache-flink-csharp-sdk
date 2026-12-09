using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the DeleteApplication operation.
/// </summary>
public sealed record DeleteApplicationOperationRequest
{
    public required XAmzTargetDeleteApplication XAmzTarget { get; init; }
}
