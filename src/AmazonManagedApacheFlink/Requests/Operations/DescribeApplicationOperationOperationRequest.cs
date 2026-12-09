using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.Operations;

/// <summary>
/// The inputs of the DescribeApplicationOperation operation.
/// </summary>
public sealed record DescribeApplicationOperationOperationRequest
{
    public required XAmzTargetDescribeApplicationOperation XAmzTarget { get; init; }
}
