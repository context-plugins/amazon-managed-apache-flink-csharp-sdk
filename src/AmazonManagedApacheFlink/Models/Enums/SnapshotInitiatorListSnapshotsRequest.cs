using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Use this parameter to list only the snapshots with the specified initiator.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SnapshotInitiatorListSnapshotsRequest>))]
public sealed class SnapshotInitiatorListSnapshotsRequest : OpenStringEnum<SnapshotInitiatorListSnapshotsRequest>
{
    private SnapshotInitiatorListSnapshotsRequest(string value) : base(value)
    {
    }

    public static readonly SnapshotInitiatorListSnapshotsRequest User = new("USER");

    public static readonly SnapshotInitiatorListSnapshotsRequest System = new("SYSTEM");

    public TResult Match<TResult>(Func<TResult> onUser, Func<TResult> onSystem, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == System => onSystem(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onSystem, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == System) onSystem();
        else otherwise(Value);
    }
}
