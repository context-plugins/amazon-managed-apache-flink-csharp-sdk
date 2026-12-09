using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Describes the snapshot mode of a Managed Service for Apache Flink application.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SnapshotModeApplicationSnapshotConfigurationDescription>))]
public sealed class SnapshotModeApplicationSnapshotConfigurationDescription : OpenStringEnum<SnapshotModeApplicationSnapshotConfigurationDescription>
{
    private SnapshotModeApplicationSnapshotConfigurationDescription(string value) : base(value)
    {
    }

    public static readonly SnapshotModeApplicationSnapshotConfigurationDescription ApplicationSnapshotsLegacy = new(
        "APPLICATION_SNAPSHOTS_LEGACY");

    public static readonly SnapshotModeApplicationSnapshotConfigurationDescription EnhancedSnapshots = new(
        "ENHANCED_SNAPSHOTS");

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
