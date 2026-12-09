using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Use this parameter to list only the snapshots with the specified status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SnapshotStatusListSnapshotsRequest>))]
public sealed class SnapshotStatusListSnapshotsRequest : OpenStringEnum<SnapshotStatusListSnapshotsRequest>
{
    private SnapshotStatusListSnapshotsRequest(string value) : base(value)
    {
    }

    public static readonly SnapshotStatusListSnapshotsRequest Creating = new("CREATING");

    public static readonly SnapshotStatusListSnapshotsRequest Ready = new("READY");

    public static readonly SnapshotStatusListSnapshotsRequest Deleting = new("DELETING");

    public static readonly SnapshotStatusListSnapshotsRequest Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onReady,
        Func<TResult> onDeleting,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Ready => onReady(),
            _ when this == Deleting => onDeleting(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating, Action onReady, Action onDeleting, Action onFailed, Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Ready) onReady();
        else if (this == Deleting) onDeleting();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
