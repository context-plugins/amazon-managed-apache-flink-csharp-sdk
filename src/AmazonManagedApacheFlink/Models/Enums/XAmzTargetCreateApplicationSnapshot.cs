using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateApplicationSnapshot>))]
public sealed class XAmzTargetCreateApplicationSnapshot : OpenStringEnum<XAmzTargetCreateApplicationSnapshot>
{
    private XAmzTargetCreateApplicationSnapshot(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateApplicationSnapshot KinesisAnalytics20180523CreateApplicationSnapshot = new(
        "KinesisAnalytics_20180523.CreateApplicationSnapshot");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523CreateApplicationSnapshot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523CreateApplicationSnapshot => onKinesisAnalytics20180523CreateApplicationSnapshot(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523CreateApplicationSnapshot, Action<string> otherwise)
    {
        if (this ==
            KinesisAnalytics20180523CreateApplicationSnapshot) onKinesisAnalytics20180523CreateApplicationSnapshot();
        else otherwise(Value);
    }
}
