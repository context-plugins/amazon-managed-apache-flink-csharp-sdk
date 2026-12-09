using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopApplication>))]
public sealed class XAmzTargetStopApplication : OpenStringEnum<XAmzTargetStopApplication>
{
    private XAmzTargetStopApplication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopApplication KinesisAnalytics20180523StopApplication = new(
        "KinesisAnalytics_20180523.StopApplication");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523StopApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KinesisAnalytics20180523StopApplication => onKinesisAnalytics20180523StopApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523StopApplication, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523StopApplication) onKinesisAnalytics20180523StopApplication();
        else otherwise(Value);
    }
}
