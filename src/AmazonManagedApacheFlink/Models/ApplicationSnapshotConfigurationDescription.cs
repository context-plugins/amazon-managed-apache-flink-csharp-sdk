using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record ApplicationSnapshotConfigurationDescription
{
    /// <summary>
    /// Describes whether snapshots are enabled for a Managed Service for Apache Flink application.
    /// </summary>
    [JsonPropertyName("SnapshotsEnabled")]
    public required bool SnapshotsEnabled { get; init; }

    /// <summary>
    /// Describes the snapshot mode of a Managed Service for Apache Flink application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotMode")]
    public SnapshotModeApplicationSnapshotConfigurationDescription? SnapshotMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
