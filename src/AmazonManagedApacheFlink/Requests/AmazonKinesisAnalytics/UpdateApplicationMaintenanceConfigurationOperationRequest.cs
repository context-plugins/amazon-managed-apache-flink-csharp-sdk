using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the UpdateApplicationMaintenanceConfiguration operation.
/// </summary>
public sealed record UpdateApplicationMaintenanceConfigurationOperationRequest
{
    public required XAmzTargetUpdateApplicationMaintenanceConfiguration XAmzTarget { get; init; }
}
