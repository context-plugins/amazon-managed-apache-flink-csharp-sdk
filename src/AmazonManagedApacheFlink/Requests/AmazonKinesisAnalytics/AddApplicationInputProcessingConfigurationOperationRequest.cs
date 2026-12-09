using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the AddApplicationInputProcessingConfiguration operation.
/// </summary>
public sealed record AddApplicationInputProcessingConfigurationOperationRequest
{
    public required XAmzTargetAddApplicationInputProcessingConfiguration XAmzTarget { get; init; }
}
