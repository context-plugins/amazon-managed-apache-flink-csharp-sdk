using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeApplication>))]
public sealed class XAmzTargetDescribeApplication : OpenStringEnum<XAmzTargetDescribeApplication>
{
    private XAmzTargetDescribeApplication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeApplication KinesisAnalytics20180523DescribeApplication = new(
        "KinesisAnalytics_20180523.DescribeApplication");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523DescribeApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523DescribeApplication => onKinesisAnalytics20180523DescribeApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523DescribeApplication, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523DescribeApplication) onKinesisAnalytics20180523DescribeApplication();
        else otherwise(Value);
    }
}
