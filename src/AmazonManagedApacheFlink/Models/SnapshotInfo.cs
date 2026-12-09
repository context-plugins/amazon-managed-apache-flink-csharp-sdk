using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record SnapshotInfo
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
    /// The ARN of the enhanced snapshot.
    /// </summary>
    [JsonPropertyName("SnapshotArn")]
    public required string SnapshotArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the enhanced snapshot.
    /// </summary>
    [JsonPropertyName("SnapshotStatus")]
    public required SnapshotStatusVariantEpbpvc SnapshotStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp that indicates when the snapshot was created.
    /// </summary>
    [JsonPropertyName("SnapshotCreationTimestamp")]
    public required DateTimeOffset SnapshotCreationTimestamp { get; init; }

    /// <summary>
    /// Indicates who initiated the snapshot. USER indicates a snapshot that you created or imported. SYSTEM indicates a snapshot that Managed Service for Apache Flink created.
    /// </summary>
    [JsonPropertyName("SnapshotInitiator")]
    public required SnapshotInitiator SnapshotInitiator
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The operation that created the snapshot.
    /// </summary>
    [JsonPropertyName("SnapshotInitiatorOperation")]
    public required SnapshotInitiatorOperation SnapshotInitiatorOperation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceApplicationName")]
    public string? SourceApplicationName { get; init; }

    /// <summary>
    /// The format of the snapshot.
    /// </summary>
    [JsonPropertyName("SnapshotFormat")]
    public string SnapshotFormat { get; } = "CANONICAL";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
