using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the CreateApplicationPresignedUrl operation.
/// </summary>
public sealed record CreateApplicationPresignedUrlOperationRequest
{
    public required XAmzTargetCreateApplicationPresignedUrl XAmzTarget { get; init; }
}
