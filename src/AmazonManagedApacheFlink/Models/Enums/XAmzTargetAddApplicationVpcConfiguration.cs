using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAddApplicationVpcConfiguration>))]
public sealed class XAmzTargetAddApplicationVpcConfiguration : OpenStringEnum<XAmzTargetAddApplicationVpcConfiguration>
{
    private XAmzTargetAddApplicationVpcConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAddApplicationVpcConfiguration KinesisAnalytics20180523AddApplicationVpcConfiguration = new(
        "KinesisAnalytics_20180523.AddApplicationVpcConfiguration");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523AddApplicationVpcConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523AddApplicationVpcConfiguration => onKinesisAnalytics20180523AddApplicationVpcConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523AddApplicationVpcConfiguration, Action<string> otherwise)
    {
        if (this ==
            KinesisAnalytics20180523AddApplicationVpcConfiguration) onKinesisAnalytics20180523AddApplicationVpcConfiguration();
        else otherwise(Value);
    }
}
