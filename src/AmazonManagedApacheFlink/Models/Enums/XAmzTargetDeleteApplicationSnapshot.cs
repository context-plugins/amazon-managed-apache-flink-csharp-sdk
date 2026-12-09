using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteApplicationSnapshot>))]
public sealed class XAmzTargetDeleteApplicationSnapshot : OpenStringEnum<XAmzTargetDeleteApplicationSnapshot>
{
    private XAmzTargetDeleteApplicationSnapshot(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteApplicationSnapshot KinesisAnalytics20180523DeleteApplicationSnapshot = new(
        "KinesisAnalytics_20180523.DeleteApplicationSnapshot");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523DeleteApplicationSnapshot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523DeleteApplicationSnapshot => onKinesisAnalytics20180523DeleteApplicationSnapshot(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523DeleteApplicationSnapshot, Action<string> otherwise)
    {
        if (this ==
            KinesisAnalytics20180523DeleteApplicationSnapshot) onKinesisAnalytics20180523DeleteApplicationSnapshot();
        else otherwise(Value);
    }
}
