using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListSnapshots>))]
public sealed class XAmzTargetListSnapshots : OpenStringEnum<XAmzTargetListSnapshots>
{
    private XAmzTargetListSnapshots(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListSnapshots KinesisAnalytics20180523ListSnapshots = new(
        "KinesisAnalytics_20180523.ListSnapshots");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523ListSnapshots,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KinesisAnalytics20180523ListSnapshots => onKinesisAnalytics20180523ListSnapshots(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523ListSnapshots, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523ListSnapshots) onKinesisAnalytics20180523ListSnapshots();
        else otherwise(Value);
    }
}
