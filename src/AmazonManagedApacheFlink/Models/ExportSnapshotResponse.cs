using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record ExportSnapshotResponse
{
    /// <summary>
    /// The ID of the snapshot operation. You can use this value with DescribeSnapshotOperation to track the progress of the export.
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
