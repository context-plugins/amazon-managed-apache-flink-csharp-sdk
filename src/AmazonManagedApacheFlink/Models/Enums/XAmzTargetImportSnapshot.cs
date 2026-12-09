using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetImportSnapshot>))]
public sealed class XAmzTargetImportSnapshot : OpenStringEnum<XAmzTargetImportSnapshot>
{
    private XAmzTargetImportSnapshot(string value) : base(value)
    {
    }

    public static readonly XAmzTargetImportSnapshot KinesisAnalytics20180523ImportSnapshot = new(
        "KinesisAnalytics_20180523.ImportSnapshot");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523ImportSnapshot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KinesisAnalytics20180523ImportSnapshot => onKinesisAnalytics20180523ImportSnapshot(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523ImportSnapshot, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523ImportSnapshot) onKinesisAnalytics20180523ImportSnapshot();
        else otherwise(Value);
    }
}
