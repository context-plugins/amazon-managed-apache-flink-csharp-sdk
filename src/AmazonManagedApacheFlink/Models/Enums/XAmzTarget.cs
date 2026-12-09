using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget KinesisAnalytics20180523AddApplicationCloudWatchLoggingOption = new(
        "KinesisAnalytics_20180523.AddApplicationCloudWatchLoggingOption");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523AddApplicationCloudWatchLoggingOption,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523AddApplicationCloudWatchLoggingOption => onKinesisAnalytics20180523AddApplicationCloudWatchLoggingOption(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523AddApplicationCloudWatchLoggingOption, Action<string> otherwise)
    {
        if (this ==
            KinesisAnalytics20180523AddApplicationCloudWatchLoggingOption) onKinesisAnalytics20180523AddApplicationCloudWatchLoggingOption();
        else otherwise(Value);
    }
}
