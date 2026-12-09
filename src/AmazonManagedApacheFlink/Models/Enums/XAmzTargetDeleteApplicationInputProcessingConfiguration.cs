using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteApplicationInputProcessingConfiguration>))]
public sealed class XAmzTargetDeleteApplicationInputProcessingConfiguration : OpenStringEnum<XAmzTargetDeleteApplicationInputProcessingConfiguration>
{
    private XAmzTargetDeleteApplicationInputProcessingConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteApplicationInputProcessingConfiguration KinesisAnalytics20180523DeleteApplicationInputProcessingConfiguration = new(
        "KinesisAnalytics_20180523.DeleteApplicationInputProcessingConfiguration");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523DeleteApplicationInputProcessingConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523DeleteApplicationInputProcessingConfiguration => onKinesisAnalytics20180523DeleteApplicationInputProcessingConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523DeleteApplicationInputProcessingConfiguration,
        Action<string> otherwise)
    {
        if (this ==
            KinesisAnalytics20180523DeleteApplicationInputProcessingConfiguration) onKinesisAnalytics20180523DeleteApplicationInputProcessingConfiguration();
        else otherwise(Value);
    }
}
