using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record ApplicationSnapshotConfiguration
{
    /// <summary>
    /// Describes whether snapshots are enabled for a Managed Service for Apache Flink application.
    /// </summary>
    [JsonPropertyName("SnapshotsEnabled")]
    public required bool SnapshotsEnabled { get; init; }

    /// <summary>
    /// Specifies the snapshot mode for a Managed Service for Apache Flink application. To use enhanced snapshots, specify ENHANCED_SNAPSHOTS. If you don't specify this parameter, the application uses APPLICATION_SNAPSHOTS_LEGACY. For more information, see Enhanced Snapshots. To use ENHANCED_SNAPSHOTS, the application must use Apache Flink version 1.20 or later.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotMode")]
    public SnapshotMode? SnapshotMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
