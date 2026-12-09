using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the DescribeApplication operation.
/// </summary>
public sealed record DescribeApplicationRequest1
{
    public required XAmzTargetDescribeApplication XAmzTarget { get; init; }
}
