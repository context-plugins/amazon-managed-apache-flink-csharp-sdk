using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Requests.AmazonKinesisAnalytics;

/// <summary>
/// The inputs of the DeleteApplicationReferenceDataSource operation.
/// </summary>
public sealed record DeleteApplicationReferenceDataSourceOperationRequest
{
    public required XAmzTargetDeleteApplicationReferenceDataSource XAmzTarget { get; init; }
}
