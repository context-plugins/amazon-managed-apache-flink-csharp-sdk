using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// The status of the snapshot. When Managed Service for Apache Flink accepts the request, the status is DELETING. If a snapshot operation, such as an export, uses the snapshot, the status stays DELETING until that operation finishes and Managed Service for Apache Flink deletes the snapshot.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SnapshotStatusDeleteSnapshotResponse>))]
public sealed class SnapshotStatusDeleteSnapshotResponse : OpenStringEnum<SnapshotStatusDeleteSnapshotResponse>
{
    private SnapshotStatusDeleteSnapshotResponse(string value) : base(value)
    {
    }

    public static readonly SnapshotStatusDeleteSnapshotResponse Creating = new("CREATING");

    public static readonly SnapshotStatusDeleteSnapshotResponse Ready = new("READY");

    public static readonly SnapshotStatusDeleteSnapshotResponse Deleting = new("DELETING");

    public static readonly SnapshotStatusDeleteSnapshotResponse Failed = new("FAILED");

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
