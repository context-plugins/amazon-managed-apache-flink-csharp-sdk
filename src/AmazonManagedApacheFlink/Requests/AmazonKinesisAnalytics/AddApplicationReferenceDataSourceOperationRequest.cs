using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the AddApplicationReferenceDataSource operation.
/// </summary>
public sealed record AddApplicationReferenceDataSourceOperationRequest
{
    public required XAmzTargetAddApplicationReferenceDataSource XAmzTarget { get; init; }
}
