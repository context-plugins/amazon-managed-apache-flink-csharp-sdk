using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeApplicationVersion>))]
public sealed class XAmzTargetDescribeApplicationVersion : OpenStringEnum<XAmzTargetDescribeApplicationVersion>
{
    private XAmzTargetDescribeApplicationVersion(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeApplicationVersion KinesisAnalytics20180523DescribeApplicationVersion = new(
        "KinesisAnalytics_20180523.DescribeApplicationVersion");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523DescribeApplicationVersion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523DescribeApplicationVersion => onKinesisAnalytics20180523DescribeApplicationVersion(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523DescribeApplicationVersion, Action<string> otherwise)
    {
        if (this ==
            KinesisAnalytics20180523DescribeApplicationVersion) onKinesisAnalytics20180523DescribeApplicationVersion();
        else otherwise(Value);
    }
}
