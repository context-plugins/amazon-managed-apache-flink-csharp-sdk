using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// The status of the application snapshot.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SnapshotStatus>))]
public sealed class SnapshotStatus : OpenStringEnum<SnapshotStatus>
{
    private SnapshotStatus(string value) : base(value)
    {
    }

    public static readonly SnapshotStatus Creating = new("CREATING");

    public static readonly SnapshotStatus Ready = new("READY");

    public static readonly SnapshotStatus Deleting = new("DELETING");

    public static readonly SnapshotStatus Failed = new("FAILED");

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
