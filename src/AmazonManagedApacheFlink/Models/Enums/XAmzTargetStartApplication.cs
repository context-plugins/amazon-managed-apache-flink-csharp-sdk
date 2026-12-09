using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartApplication>))]
public sealed class XAmzTargetStartApplication : OpenStringEnum<XAmzTargetStartApplication>
{
    private XAmzTargetStartApplication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartApplication KinesisAnalytics20180523StartApplication = new(
        "KinesisAnalytics_20180523.StartApplication");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523StartApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KinesisAnalytics20180523StartApplication => onKinesisAnalytics20180523StartApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523StartApplication, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523StartApplication) onKinesisAnalytics20180523StartApplication();
        else otherwise(Value);
    }
}
