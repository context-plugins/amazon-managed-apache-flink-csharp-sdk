using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteApplicationCloudWatchLoggingOption>))]
public sealed class XAmzTargetDeleteApplicationCloudWatchLoggingOption : OpenStringEnum<XAmzTargetDeleteApplicationCloudWatchLoggingOption>
{
    private XAmzTargetDeleteApplicationCloudWatchLoggingOption(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteApplicationCloudWatchLoggingOption KinesisAnalytics20180523DeleteApplicationCloudWatchLoggingOption = new(
        "KinesisAnalytics_20180523.DeleteApplicationCloudWatchLoggingOption");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523DeleteApplicationCloudWatchLoggingOption,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523DeleteApplicationCloudWatchLoggingOption => onKinesisAnalytics20180523DeleteApplicationCloudWatchLoggingOption(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523DeleteApplicationCloudWatchLoggingOption,
        Action<string> otherwise)
    {
        if (this ==
            KinesisAnalytics20180523DeleteApplicationCloudWatchLoggingOption) onKinesisAnalytics20180523DeleteApplicationCloudWatchLoggingOption();
        else otherwise(Value);
    }
}
