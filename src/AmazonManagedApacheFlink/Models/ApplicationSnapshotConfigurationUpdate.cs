using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record ApplicationSnapshotConfigurationUpdate
{
    /// <summary>
    /// Describes updates to whether snapshots are enabled for an application.
    /// </summary>
    [JsonPropertyName("SnapshotsEnabledUpdate")]
    public required bool SnapshotsEnabledUpdate { get; init; }

    /// <summary>
    /// Describes updates to the snapshot mode of a Managed Service for Apache Flink application. You can update the snapshot mode from APPLICATION_SNAPSHOTS_LEGACY to ENHANCED_SNAPSHOTS. You can't use UpdateApplication to change the snapshot mode back to APPLICATION_SNAPSHOTS_LEGACY. To return to APPLICATION_SNAPSHOTS_LEGACY, use RollbackApplication. After you update an application that uses ENHANCED_SNAPSHOTS, you can't roll it back to APPLICATION_SNAPSHOTS_LEGACY. To use ENHANCED_SNAPSHOTS, the application must use Apache Flink version 1.20 or later.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotModeUpdate")]
    public SnapshotModeUpdate? SnapshotModeUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
