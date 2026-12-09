using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteApplicationOutput>))]
public sealed class XAmzTargetDeleteApplicationOutput : OpenStringEnum<XAmzTargetDeleteApplicationOutput>
{
    private XAmzTargetDeleteApplicationOutput(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteApplicationOutput KinesisAnalytics20180523DeleteApplicationOutput = new(
        "KinesisAnalytics_20180523.DeleteApplicationOutput");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523DeleteApplicationOutput,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523DeleteApplicationOutput => onKinesisAnalytics20180523DeleteApplicationOutput(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523DeleteApplicationOutput, Action<string> otherwise)
    {
        if (this ==
            KinesisAnalytics20180523DeleteApplicationOutput) onKinesisAnalytics20180523DeleteApplicationOutput();
        else otherwise(Value);
    }
}
