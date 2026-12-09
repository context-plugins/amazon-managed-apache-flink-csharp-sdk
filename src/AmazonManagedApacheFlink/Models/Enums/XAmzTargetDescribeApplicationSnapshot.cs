using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeApplicationSnapshot>))]
public sealed class XAmzTargetDescribeApplicationSnapshot : OpenStringEnum<XAmzTargetDescribeApplicationSnapshot>
{
    private XAmzTargetDescribeApplicationSnapshot(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeApplicationSnapshot KinesisAnalytics20180523DescribeApplicationSnapshot = new(
        "KinesisAnalytics_20180523.DescribeApplicationSnapshot");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523DescribeApplicationSnapshot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523DescribeApplicationSnapshot => onKinesisAnalytics20180523DescribeApplicationSnapshot(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523DescribeApplicationSnapshot, Action<string> otherwise)
    {
        if (this ==
            KinesisAnalytics20180523DescribeApplicationSnapshot) onKinesisAnalytics20180523DescribeApplicationSnapshot();
        else otherwise(Value);
    }
}
