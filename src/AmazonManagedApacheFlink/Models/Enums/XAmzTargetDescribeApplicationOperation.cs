using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeApplicationOperation>))]
public sealed class XAmzTargetDescribeApplicationOperation : OpenStringEnum<XAmzTargetDescribeApplicationOperation>
{
    private XAmzTargetDescribeApplicationOperation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeApplicationOperation KinesisAnalytics20180523DescribeApplicationOperation = new(
        "KinesisAnalytics_20180523.DescribeApplicationOperation");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523DescribeApplicationOperation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523DescribeApplicationOperation => onKinesisAnalytics20180523DescribeApplicationOperation(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523DescribeApplicationOperation, Action<string> otherwise)
    {
        if (this ==
            KinesisAnalytics20180523DescribeApplicationOperation) onKinesisAnalytics20180523DescribeApplicationOperation();
        else otherwise(Value);
    }
}
