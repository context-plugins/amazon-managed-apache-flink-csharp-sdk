using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteSnapshot>))]
public sealed class XAmzTargetDeleteSnapshot : OpenStringEnum<XAmzTargetDeleteSnapshot>
{
    private XAmzTargetDeleteSnapshot(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteSnapshot KinesisAnalytics20180523DeleteSnapshot = new(
        "KinesisAnalytics_20180523.DeleteSnapshot");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523DeleteSnapshot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KinesisAnalytics20180523DeleteSnapshot => onKinesisAnalytics20180523DeleteSnapshot(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523DeleteSnapshot, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523DeleteSnapshot) onKinesisAnalytics20180523DeleteSnapshot();
        else otherwise(Value);
    }
}
