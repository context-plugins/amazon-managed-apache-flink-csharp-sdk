using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the AddApplicationVpcConfiguration operation.
/// </summary>
public sealed record AddApplicationVpcConfigurationOperationRequest
{
    public required XAmzTargetAddApplicationVpcConfiguration XAmzTarget { get; init; }
}
