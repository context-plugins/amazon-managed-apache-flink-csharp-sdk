using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Use this parameter to list only the operations of the specified type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SnapshotOperationListSnapshotOperationsRequest>))]
public sealed class SnapshotOperationListSnapshotOperationsRequest : OpenStringEnum<SnapshotOperationListSnapshotOperationsRequest>
{
    private SnapshotOperationListSnapshotOperationsRequest(string value) : base(value)
    {
    }

    public static readonly SnapshotOperationListSnapshotOperationsRequest CreateSnapshot = new("CreateSnapshot");

    public static readonly SnapshotOperationListSnapshotOperationsRequest DeleteSnapshot = new("DeleteSnapshot");

    public static readonly SnapshotOperationListSnapshotOperationsRequest ImportSnapshot = new("ImportSnapshot");

    public static readonly SnapshotOperationListSnapshotOperationsRequest ExportSnapshot = new("ExportSnapshot");

    public static readonly SnapshotOperationListSnapshotOperationsRequest SystemCreateSnapshot = new(
        "SystemCreateSnapshot");

    public TResult Match<TResult>(Func<TResult> onCreateSnapshot,
        Func<TResult> onDeleteSnapshot,
        Func<TResult> onImportSnapshot,
        Func<TResult> onExportSnapshot,
        Func<TResult> onSystemCreateSnapshot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateSnapshot => onCreateSnapshot(),
            _ when this == DeleteSnapshot => onDeleteSnapshot(),
            _ when this == ImportSnapshot => onImportSnapshot(),
            _ when this == ExportSnapshot => onExportSnapshot(),
            _ when this == SystemCreateSnapshot => onSystemCreateSnapshot(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateSnapshot,
        Action onDeleteSnapshot,
        Action onImportSnapshot,
        Action onExportSnapshot,
        Action onSystemCreateSnapshot,
        Action<string> otherwise)
    {
        if (this == CreateSnapshot) onCreateSnapshot();
        else if (this == DeleteSnapshot) onDeleteSnapshot();
        else if (this == ImportSnapshot) onImportSnapshot();
        else if (this == ExportSnapshot) onExportSnapshot();
        else if (this == SystemCreateSnapshot) onSystemCreateSnapshot();
        else otherwise(Value);
    }
}
