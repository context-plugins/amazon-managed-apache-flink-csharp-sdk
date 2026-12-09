using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.Operations;

/// <summary>
/// The inputs of the ListApplicationOperations operation.
/// </summary>
public sealed record ListApplicationOperationsOperationRequest
{
    public required XAmzTargetListApplicationOperations XAmzTarget { get; init; }
}
