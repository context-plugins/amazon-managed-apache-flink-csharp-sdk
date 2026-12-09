using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the DeleteApplicationInputProcessingConfiguration operation.
/// </summary>
public sealed record DeleteApplicationInputProcessingConfigurationOperationRequest
{
    public required XAmzTargetDeleteApplicationInputProcessingConfiguration XAmzTarget { get; init; }
}
