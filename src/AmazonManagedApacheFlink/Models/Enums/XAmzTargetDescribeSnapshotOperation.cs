using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeSnapshotOperation>))]
public sealed class XAmzTargetDescribeSnapshotOperation : OpenStringEnum<XAmzTargetDescribeSnapshotOperation>
{
    private XAmzTargetDescribeSnapshotOperation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeSnapshotOperation KinesisAnalytics20180523DescribeSnapshotOperation = new(
        "KinesisAnalytics_20180523.DescribeSnapshotOperation");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523DescribeSnapshotOperation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523DescribeSnapshotOperation => onKinesisAnalytics20180523DescribeSnapshotOperation(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523DescribeSnapshotOperation, Action<string> otherwise)
    {
        if (this ==
            KinesisAnalytics20180523DescribeSnapshotOperation) onKinesisAnalytics20180523DescribeSnapshotOperation();
        else otherwise(Value);
    }
}
