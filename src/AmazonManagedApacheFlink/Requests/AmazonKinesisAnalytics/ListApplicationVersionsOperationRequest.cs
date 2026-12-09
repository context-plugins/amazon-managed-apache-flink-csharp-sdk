using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the ListApplicationVersions operation.
/// </summary>
public sealed record ListApplicationVersionsOperationRequest
{
    public required XAmzTargetListApplicationVersions XAmzTarget { get; init; }
}
