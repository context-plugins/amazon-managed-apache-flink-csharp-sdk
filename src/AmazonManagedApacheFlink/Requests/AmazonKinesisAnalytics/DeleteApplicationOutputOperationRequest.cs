using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the DeleteApplicationOutput operation.
/// </summary>
public sealed record DeleteApplicationOutputOperationRequest
{
    public required XAmzTargetDeleteApplicationOutput XAmzTarget { get; init; }
}
