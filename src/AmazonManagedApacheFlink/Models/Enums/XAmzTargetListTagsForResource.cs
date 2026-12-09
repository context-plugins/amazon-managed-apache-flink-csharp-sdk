using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource KinesisAnalytics20180523ListTagsForResource = new(
        "KinesisAnalytics_20180523.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523ListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523ListTagsForResource => onKinesisAnalytics20180523ListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523ListTagsForResource, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523ListTagsForResource) onKinesisAnalytics20180523ListTagsForResource();
        else otherwise(Value);
    }
}
