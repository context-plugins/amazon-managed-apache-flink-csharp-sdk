using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the AddApplicationCloudWatchLoggingOption operation.
/// </summary>
public sealed record AddApplicationCloudWatchLoggingOptionOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
