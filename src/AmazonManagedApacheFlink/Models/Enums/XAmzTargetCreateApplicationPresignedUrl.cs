using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateApplicationPresignedUrl>))]
public sealed class XAmzTargetCreateApplicationPresignedUrl : OpenStringEnum<XAmzTargetCreateApplicationPresignedUrl>
{
    private XAmzTargetCreateApplicationPresignedUrl(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateApplicationPresignedUrl KinesisAnalytics20180523CreateApplicationPresignedUrl = new(
        "KinesisAnalytics_20180523.CreateApplicationPresignedUrl");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523CreateApplicationPresignedUrl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523CreateApplicationPresignedUrl => onKinesisAnalytics20180523CreateApplicationPresignedUrl(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523CreateApplicationPresignedUrl, Action<string> otherwise)
    {
        if (this ==
            KinesisAnalytics20180523CreateApplicationPresignedUrl) onKinesisAnalytics20180523CreateApplicationPresignedUrl();
        else otherwise(Value);
    }
}
