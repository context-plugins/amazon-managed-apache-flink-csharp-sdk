using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource KinesisAnalytics20180523UntagResource = new(
        "KinesisAnalytics_20180523.UntagResource");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523UntagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KinesisAnalytics20180523UntagResource => onKinesisAnalytics20180523UntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523UntagResource, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523UntagResource) onKinesisAnalytics20180523UntagResource();
        else otherwise(Value);
    }
}
