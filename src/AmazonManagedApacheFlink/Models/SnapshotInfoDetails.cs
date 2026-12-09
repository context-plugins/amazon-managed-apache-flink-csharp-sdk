using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record SnapshotInfoDetails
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
    /// The summary description of the snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotDescription")]
    public string? SnapshotDescription { get; init; }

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
    /// The Flink runtime of the application that the snapshot was created from. This field is not present for imported snapshots.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuntimeEnvironment")]
    public RuntimeEnvironmentAmazonKinesisAnalyticsSnapshotApi? RuntimeEnvironment { get; init; }

    /// <summary>
    /// The size of the snapshot, in bytes. The value is 0 until the snapshot status is READY.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotSizeInBytes")]
    public int? SnapshotSizeInBytes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotEncryptionConfigurationDescription")]
    public SnapshotEncryptionConfiguration? SnapshotEncryptionConfigurationDescription { get; init; }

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

    [JsonPropertyName("SnapshotSourceDescription")]
    public required SnapshotSourceDescription SnapshotSourceDescription
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The format of the snapshot.
    /// </summary>
    [JsonPropertyName("SnapshotFormat")]
    public string SnapshotFormat { get; } = "CANONICAL";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
