using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Use this parameter to list only the snapshots that were created by the specified operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SnapshotInitiatorOperationListSnapshotsRequest>))]
public sealed class SnapshotInitiatorOperationListSnapshotsRequest : OpenStringEnum<SnapshotInitiatorOperationListSnapshotsRequest>
{
    private SnapshotInitiatorOperationListSnapshotsRequest(string value) : base(value)
    {
    }

    public static readonly SnapshotInitiatorOperationListSnapshotsRequest CreateSnapshot = new("CreateSnapshot");

    public static readonly SnapshotInitiatorOperationListSnapshotsRequest ImportSnapshot = new("ImportSnapshot");

    public static readonly SnapshotInitiatorOperationListSnapshotsRequest SystemCreateSnapshot = new(
        "SystemCreateSnapshot");

    public TResult Match<TResult>(Func<TResult> onCreateSnapshot,
        Func<TResult> onImportSnapshot,
        Func<TResult> onSystemCreateSnapshot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateSnapshot => onCreateSnapshot(),
            _ when this == ImportSnapshot => onImportSnapshot(),
            _ when this == SystemCreateSnapshot => onSystemCreateSnapshot(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateSnapshot,
        Action onImportSnapshot,
        Action onSystemCreateSnapshot,
        Action<string> otherwise)
    {
        if (this == CreateSnapshot) onCreateSnapshot();
        else if (this == ImportSnapshot) onImportSnapshot();
        else if (this == SystemCreateSnapshot) onSystemCreateSnapshot();
        else otherwise(Value);
    }
}
