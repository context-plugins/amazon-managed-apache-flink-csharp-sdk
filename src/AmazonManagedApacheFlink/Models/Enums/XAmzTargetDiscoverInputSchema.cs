using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDiscoverInputSchema>))]
public sealed class XAmzTargetDiscoverInputSchema : OpenStringEnum<XAmzTargetDiscoverInputSchema>
{
    private XAmzTargetDiscoverInputSchema(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDiscoverInputSchema KinesisAnalytics20180523DiscoverInputSchema = new(
        "KinesisAnalytics_20180523.DiscoverInputSchema");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523DiscoverInputSchema,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523DiscoverInputSchema => onKinesisAnalytics20180523DiscoverInputSchema(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523DiscoverInputSchema, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523DiscoverInputSchema) onKinesisAnalytics20180523DiscoverInputSchema();
        else otherwise(Value);
    }
}
