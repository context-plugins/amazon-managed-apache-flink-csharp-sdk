using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListApplicationVersions>))]
public sealed class XAmzTargetListApplicationVersions : OpenStringEnum<XAmzTargetListApplicationVersions>
{
    private XAmzTargetListApplicationVersions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListApplicationVersions KinesisAnalytics20180523ListApplicationVersions = new(
        "KinesisAnalytics_20180523.ListApplicationVersions");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523ListApplicationVersions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523ListApplicationVersions => onKinesisAnalytics20180523ListApplicationVersions(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523ListApplicationVersions, Action<string> otherwise)
    {
        if (this ==
            KinesisAnalytics20180523ListApplicationVersions) onKinesisAnalytics20180523ListApplicationVersions();
        else otherwise(Value);
    }
}
