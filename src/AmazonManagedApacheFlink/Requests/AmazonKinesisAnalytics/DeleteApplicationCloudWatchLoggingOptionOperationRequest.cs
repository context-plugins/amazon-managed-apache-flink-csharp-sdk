using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the DeleteApplicationCloudWatchLoggingOption operation.
/// </summary>
public sealed record DeleteApplicationCloudWatchLoggingOptionOperationRequest
{
    public required XAmzTargetDeleteApplicationCloudWatchLoggingOption XAmzTarget { get; init; }
}
