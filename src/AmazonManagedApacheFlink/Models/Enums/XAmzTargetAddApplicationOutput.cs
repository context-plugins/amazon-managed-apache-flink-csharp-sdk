using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAddApplicationOutput>))]
public sealed class XAmzTargetAddApplicationOutput : OpenStringEnum<XAmzTargetAddApplicationOutput>
{
    private XAmzTargetAddApplicationOutput(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAddApplicationOutput KinesisAnalytics20180523AddApplicationOutput = new(
        "KinesisAnalytics_20180523.AddApplicationOutput");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523AddApplicationOutput,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523AddApplicationOutput => onKinesisAnalytics20180523AddApplicationOutput(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523AddApplicationOutput, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523AddApplicationOutput) onKinesisAnalytics20180523AddApplicationOutput();
        else otherwise(Value);
    }
}
