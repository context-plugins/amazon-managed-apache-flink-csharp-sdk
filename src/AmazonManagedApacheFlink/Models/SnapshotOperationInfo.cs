using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record SnapshotOperationInfo
{
    /// <summary>
    /// The ID of the snapshot operation.
    /// </summary>
    [JsonPropertyName("SnapshotOperationId")]
    public required string SnapshotOperationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of operation that was performed on the snapshot.
    /// </summary>
    [JsonPropertyName("SnapshotOperation")]
    public required SnapshotOperation SnapshotOperation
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

    /// <summary>
    /// The timestamp that indicates when the operation was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The timestamp that indicates when the operation finished. This field is present only after the operation completes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
