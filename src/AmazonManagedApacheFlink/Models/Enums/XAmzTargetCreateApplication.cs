using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateApplication>))]
public sealed class XAmzTargetCreateApplication : OpenStringEnum<XAmzTargetCreateApplication>
{
    private XAmzTargetCreateApplication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateApplication KinesisAnalytics20180523CreateApplication = new(
        "KinesisAnalytics_20180523.CreateApplication");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523CreateApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KinesisAnalytics20180523CreateApplication => onKinesisAnalytics20180523CreateApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523CreateApplication, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523CreateApplication) onKinesisAnalytics20180523CreateApplication();
        else otherwise(Value);
    }
}
