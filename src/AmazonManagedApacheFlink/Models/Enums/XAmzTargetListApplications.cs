using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListApplications>))]
public sealed class XAmzTargetListApplications : OpenStringEnum<XAmzTargetListApplications>
{
    private XAmzTargetListApplications(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListApplications KinesisAnalytics20180523ListApplications = new(
        "KinesisAnalytics_20180523.ListApplications");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523ListApplications,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KinesisAnalytics20180523ListApplications => onKinesisAnalytics20180523ListApplications(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523ListApplications, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523ListApplications) onKinesisAnalytics20180523ListApplications();
        else otherwise(Value);
    }
}
