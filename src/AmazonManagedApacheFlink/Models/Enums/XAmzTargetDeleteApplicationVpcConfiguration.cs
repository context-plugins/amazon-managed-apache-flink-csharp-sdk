using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteApplicationVpcConfiguration>))]
public sealed class XAmzTargetDeleteApplicationVpcConfiguration : OpenStringEnum<XAmzTargetDeleteApplicationVpcConfiguration>
{
    private XAmzTargetDeleteApplicationVpcConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteApplicationVpcConfiguration KinesisAnalytics20180523DeleteApplicationVpcConfiguration = new(
        "KinesisAnalytics_20180523.DeleteApplicationVpcConfiguration");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523DeleteApplicationVpcConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523DeleteApplicationVpcConfiguration => onKinesisAnalytics20180523DeleteApplicationVpcConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523DeleteApplicationVpcConfiguration, Action<string> otherwise)
    {
        if (this ==
            KinesisAnalytics20180523DeleteApplicationVpcConfiguration) onKinesisAnalytics20180523DeleteApplicationVpcConfiguration();
        else otherwise(Value);
    }
}
