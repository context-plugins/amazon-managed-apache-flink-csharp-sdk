using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Specifies the snapshot mode for a Managed Service for Apache Flink application. To use enhanced snapshots, specify ENHANCED_SNAPSHOTS. If you don't specify this parameter, the application uses APPLICATION_SNAPSHOTS_LEGACY. For more information, see Enhanced Snapshots. To use ENHANCED_SNAPSHOTS, the application must use Apache Flink version 1.20 or later.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SnapshotMode>))]
public sealed class SnapshotMode : OpenStringEnum<SnapshotMode>
{
    private SnapshotMode(string value) : base(value)
    {
    }

    public static readonly SnapshotMode ApplicationSnapshotsLegacy = new("APPLICATION_SNAPSHOTS_LEGACY");

    public static readonly SnapshotMode EnhancedSnapshots = new("ENHANCED_SNAPSHOTS");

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
