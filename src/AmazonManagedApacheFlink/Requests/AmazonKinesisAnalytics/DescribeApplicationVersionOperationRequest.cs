using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the DescribeApplicationVersion operation.
/// </summary>
public sealed record DescribeApplicationVersionOperationRequest
{
    public required XAmzTargetDescribeApplicationVersion XAmzTarget { get; init; }
}
