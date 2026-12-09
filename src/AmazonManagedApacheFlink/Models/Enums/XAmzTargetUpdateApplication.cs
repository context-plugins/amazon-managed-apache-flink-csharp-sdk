using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateApplication>))]
public sealed class XAmzTargetUpdateApplication : OpenStringEnum<XAmzTargetUpdateApplication>
{
    private XAmzTargetUpdateApplication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateApplication KinesisAnalytics20180523UpdateApplication = new(
        "KinesisAnalytics_20180523.UpdateApplication");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523UpdateApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KinesisAnalytics20180523UpdateApplication => onKinesisAnalytics20180523UpdateApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523UpdateApplication, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523UpdateApplication) onKinesisAnalytics20180523UpdateApplication();
        else otherwise(Value);
    }
}
