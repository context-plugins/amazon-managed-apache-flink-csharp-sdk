using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAddApplicationInput>))]
public sealed class XAmzTargetAddApplicationInput : OpenStringEnum<XAmzTargetAddApplicationInput>
{
    private XAmzTargetAddApplicationInput(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAddApplicationInput KinesisAnalytics20180523AddApplicationInput = new(
        "KinesisAnalytics_20180523.AddApplicationInput");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523AddApplicationInput,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523AddApplicationInput => onKinesisAnalytics20180523AddApplicationInput(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523AddApplicationInput, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523AddApplicationInput) onKinesisAnalytics20180523AddApplicationInput();
        else otherwise(Value);
    }
}
