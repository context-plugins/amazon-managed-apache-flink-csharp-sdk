using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAddApplicationInputProcessingConfiguration>))]
public sealed class XAmzTargetAddApplicationInputProcessingConfiguration : OpenStringEnum<XAmzTargetAddApplicationInputProcessingConfiguration>
{
    private XAmzTargetAddApplicationInputProcessingConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAddApplicationInputProcessingConfiguration KinesisAnalytics20180523AddApplicationInputProcessingConfiguration = new(
        "KinesisAnalytics_20180523.AddApplicationInputProcessingConfiguration");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523AddApplicationInputProcessingConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523AddApplicationInputProcessingConfiguration => onKinesisAnalytics20180523AddApplicationInputProcessingConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523AddApplicationInputProcessingConfiguration,
        Action<string> otherwise)
    {
        if (this ==
            KinesisAnalytics20180523AddApplicationInputProcessingConfiguration) onKinesisAnalytics20180523AddApplicationInputProcessingConfiguration();
        else otherwise(Value);
    }
}
