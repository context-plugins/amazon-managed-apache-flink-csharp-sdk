using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource KinesisAnalytics20180523TagResource = new(
        "KinesisAnalytics_20180523.TagResource");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523TagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KinesisAnalytics20180523TagResource => onKinesisAnalytics20180523TagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523TagResource, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523TagResource) onKinesisAnalytics20180523TagResource();
        else otherwise(Value);
    }
}
