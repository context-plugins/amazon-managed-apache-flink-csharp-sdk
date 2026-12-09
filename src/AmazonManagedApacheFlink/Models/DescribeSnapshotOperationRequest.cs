using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record DescribeSnapshotOperationRequest
{
    /// <summary>
    /// The name of the enhanced snapshot.
    /// </summary>
    [JsonPropertyName("SnapshotName")]
    public required string SnapshotName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the snapshot operation. You can retrieve this value using ListSnapshotOperations.
    /// </summary>
    [JsonPropertyName("SnapshotOperationId")]
    public required string SnapshotOperationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
