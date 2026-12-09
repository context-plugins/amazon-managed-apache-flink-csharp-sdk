using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeSnapshot>))]
public sealed class XAmzTargetDescribeSnapshot : OpenStringEnum<XAmzTargetDescribeSnapshot>
{
    private XAmzTargetDescribeSnapshot(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeSnapshot KinesisAnalytics20180523DescribeSnapshot = new(
        "KinesisAnalytics_20180523.DescribeSnapshot");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523DescribeSnapshot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KinesisAnalytics20180523DescribeSnapshot => onKinesisAnalytics20180523DescribeSnapshot(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523DescribeSnapshot, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523DescribeSnapshot) onKinesisAnalytics20180523DescribeSnapshot();
        else otherwise(Value);
    }
}
