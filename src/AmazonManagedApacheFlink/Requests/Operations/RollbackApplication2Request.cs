using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.Operations;

/// <summary>
/// The inputs of the RollbackApplication2 operation.
/// </summary>
public sealed record RollbackApplication2Request
{
    public required XAmzTargetRollbackApplication XAmzTarget { get; init; }
}
