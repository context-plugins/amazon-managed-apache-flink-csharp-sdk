using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListApplicationSnapshots>))]
public sealed class XAmzTargetListApplicationSnapshots : OpenStringEnum<XAmzTargetListApplicationSnapshots>
{
    private XAmzTargetListApplicationSnapshots(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListApplicationSnapshots KinesisAnalytics20180523ListApplicationSnapshots = new(
        "KinesisAnalytics_20180523.ListApplicationSnapshots");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523ListApplicationSnapshots,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523ListApplicationSnapshots => onKinesisAnalytics20180523ListApplicationSnapshots(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523ListApplicationSnapshots, Action<string> otherwise)
    {
        if (this ==
            KinesisAnalytics20180523ListApplicationSnapshots) onKinesisAnalytics20180523ListApplicationSnapshots();
        else otherwise(Value);
    }
}
