using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record DeleteSnapshotResponse
{
    /// <summary>
    /// The ARN of the enhanced snapshot.
    /// </summary>
    [JsonPropertyName("SnapshotArn")]
    public required string SnapshotArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the snapshot. When Managed Service for Apache Flink accepts the request, the status is DELETING. If a snapshot operation, such as an export, uses the snapshot, the status stays DELETING until that operation finishes and Managed Service for Apache Flink deletes the snapshot.
    /// </summary>
    [JsonPropertyName("SnapshotStatus")]
    public required SnapshotStatusDeleteSnapshotResponse SnapshotStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the snapshot operation. You can use this value with DescribeSnapshotOperation to track the progress of the operation.
    /// </summary>
    [JsonPropertyName("SnapshotOperationId")]
    public required string SnapshotOperationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the snapshot operation.
    /// </summary>
    [JsonPropertyName("SnapshotOperationStatus")]
    public required SnapshotOperationStatus SnapshotOperationStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
