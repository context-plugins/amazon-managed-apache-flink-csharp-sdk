using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// The status of the enhanced snapshot.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SnapshotStatusVariantEpbpvc>))]
public sealed class SnapshotStatusVariantEpbpvc : OpenStringEnum<SnapshotStatusVariantEpbpvc>
{
    private SnapshotStatusVariantEpbpvc(string value) : base(value)
    {
    }

    public static readonly SnapshotStatusVariantEpbpvc Creating = new("CREATING");

    public static readonly SnapshotStatusVariantEpbpvc Ready = new("READY");

    public static readonly SnapshotStatusVariantEpbpvc Deleting = new("DELETING");

    public static readonly SnapshotStatusVariantEpbpvc Failed = new("FAILED");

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
