using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Describes updates to the snapshot mode of a Managed Service for Apache Flink application. You can update the snapshot mode from APPLICATION_SNAPSHOTS_LEGACY to ENHANCED_SNAPSHOTS. You can't use UpdateApplication to change the snapshot mode back to APPLICATION_SNAPSHOTS_LEGACY. To return to APPLICATION_SNAPSHOTS_LEGACY, use RollbackApplication. After you update an application that uses ENHANCED_SNAPSHOTS, you can't roll it back to APPLICATION_SNAPSHOTS_LEGACY. To use ENHANCED_SNAPSHOTS, the application must use Apache Flink version 1.20 or later.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SnapshotModeUpdate>))]
public sealed class SnapshotModeUpdate : OpenStringEnum<SnapshotModeUpdate>
{
    private SnapshotModeUpdate(string value) : base(value)
    {
    }

    public static readonly SnapshotModeUpdate ApplicationSnapshotsLegacy = new("APPLICATION_SNAPSHOTS_LEGACY");

    public static readonly SnapshotModeUpdate EnhancedSnapshots = new("ENHANCED_SNAPSHOTS");

    public TResult Match<TResult>(Func<TResult> onApplicationSnapshotsLegacy,
        Func<TResult> onEnhancedSnapshots,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ApplicationSnapshotsLegacy => onApplicationSnapshotsLegacy(),
            _ when this == EnhancedSnapshots => onEnhancedSnapshots(),
            _ => otherwise(Value)
        };

    public void Match(Action onApplicationSnapshotsLegacy, Action onEnhancedSnapshots, Action<string> otherwise)
    {
        if (this == ApplicationSnapshotsLegacy) onApplicationSnapshotsLegacy();
        else if (this == EnhancedSnapshots) onEnhancedSnapshots();
        else otherwise(Value);
    }
}
