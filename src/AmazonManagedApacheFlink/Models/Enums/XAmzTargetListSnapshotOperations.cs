using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListSnapshotOperations>))]
public sealed class XAmzTargetListSnapshotOperations : OpenStringEnum<XAmzTargetListSnapshotOperations>
{
    private XAmzTargetListSnapshotOperations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListSnapshotOperations KinesisAnalytics20180523ListSnapshotOperations = new(
        "KinesisAnalytics_20180523.ListSnapshotOperations");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523ListSnapshotOperations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523ListSnapshotOperations => onKinesisAnalytics20180523ListSnapshotOperations(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523ListSnapshotOperations, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523ListSnapshotOperations) onKinesisAnalytics20180523ListSnapshotOperations();
        else otherwise(Value);
    }
}
