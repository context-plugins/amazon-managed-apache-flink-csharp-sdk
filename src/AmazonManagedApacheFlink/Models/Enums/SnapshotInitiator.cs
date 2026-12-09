using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Indicates who initiated the snapshot. USER indicates a snapshot that you created or imported. SYSTEM indicates a snapshot that Managed Service for Apache Flink created.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SnapshotInitiator>))]
public sealed class SnapshotInitiator : OpenStringEnum<SnapshotInitiator>
{
    private SnapshotInitiator(string value) : base(value)
    {
    }

    public static readonly SnapshotInitiator User = new("USER");

    public static readonly SnapshotInitiator System = new("SYSTEM");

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
