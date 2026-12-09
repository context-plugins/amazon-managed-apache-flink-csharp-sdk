using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteApplication>))]
public sealed class XAmzTargetDeleteApplication : OpenStringEnum<XAmzTargetDeleteApplication>
{
    private XAmzTargetDeleteApplication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteApplication KinesisAnalytics20180523DeleteApplication = new(
        "KinesisAnalytics_20180523.DeleteApplication");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523DeleteApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KinesisAnalytics20180523DeleteApplication => onKinesisAnalytics20180523DeleteApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523DeleteApplication, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523DeleteApplication) onKinesisAnalytics20180523DeleteApplication();
        else otherwise(Value);
    }
}
