using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonKinesisAnalyticsSnapshotApi>))]
public sealed class XAmzTargetAmazonKinesisAnalyticsSnapshotApi : OpenStringEnum<XAmzTargetAmazonKinesisAnalyticsSnapshotApi>
{
    private XAmzTargetAmazonKinesisAnalyticsSnapshotApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonKinesisAnalyticsSnapshotApi KinesisAnalytics20180523CreateSnapshot = new(
        "KinesisAnalytics_20180523.CreateSnapshot");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523CreateSnapshot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KinesisAnalytics20180523CreateSnapshot => onKinesisAnalytics20180523CreateSnapshot(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523CreateSnapshot, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523CreateSnapshot) onKinesisAnalytics20180523CreateSnapshot();
        else otherwise(Value);
    }
}
