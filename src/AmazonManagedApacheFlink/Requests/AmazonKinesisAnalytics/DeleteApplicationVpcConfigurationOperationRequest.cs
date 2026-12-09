using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the DeleteApplicationVpcConfiguration operation.
/// </summary>
public sealed record DeleteApplicationVpcConfigurationOperationRequest
{
    public required XAmzTargetDeleteApplicationVpcConfiguration XAmzTarget { get; init; }
}
