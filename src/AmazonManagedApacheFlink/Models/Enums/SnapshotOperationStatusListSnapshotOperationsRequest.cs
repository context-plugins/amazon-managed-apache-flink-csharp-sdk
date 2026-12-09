using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Use this parameter to list only the operations with the specified status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SnapshotOperationStatusListSnapshotOperationsRequest>))]
public sealed class SnapshotOperationStatusListSnapshotOperationsRequest : OpenStringEnum<SnapshotOperationStatusListSnapshotOperationsRequest>
{
    private SnapshotOperationStatusListSnapshotOperationsRequest(string value) : base(value)
    {
    }

    public static readonly SnapshotOperationStatusListSnapshotOperationsRequest InProgress = new("IN_PROGRESS");

    public static readonly SnapshotOperationStatusListSnapshotOperationsRequest Successful = new("SUCCESSFUL");

    public static readonly SnapshotOperationStatusListSnapshotOperationsRequest Failed = new("FAILED");

    public static readonly SnapshotOperationStatusListSnapshotOperationsRequest Cancelled = new("CANCELLED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onSuccessful,
        Func<TResult> onFailed,
        Func<TResult> onCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Successful => onSuccessful(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelled => onCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onSuccessful,
        Action onFailed,
        Action onCancelled,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Successful) onSuccessful();
        else if (this == Failed) onFailed();
        else if (this == Cancelled) onCancelled();
        else otherwise(Value);
    }
}
