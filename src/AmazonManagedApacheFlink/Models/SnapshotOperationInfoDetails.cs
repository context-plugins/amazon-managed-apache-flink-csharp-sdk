using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record SnapshotOperationInfoDetails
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
    /// The ARN of the enhanced snapshot.
    /// </summary>
    [JsonPropertyName("SnapshotArn")]
    public required string SnapshotArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceEncryptionConfigurationDescription")]
    public EncryptionConfigurationDescription? SourceEncryptionConfigurationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationEncryptionConfigurationDescription")]
    public EncryptionConfigurationDescription? DestinationEncryptionConfigurationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotSourceLocationDescription")]
    public SnapshotOperationLocationDescription? SnapshotSourceLocationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotDestinationLocationDescription")]
    public SnapshotOperationLocationDescription? SnapshotDestinationLocationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationOperationDescription")]
    public ApplicationOperationDescription? ApplicationOperationDescription { get; init; }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotOperationFailureDetails")]
    public SnapshotOperationFailureDetails? SnapshotOperationFailureDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
