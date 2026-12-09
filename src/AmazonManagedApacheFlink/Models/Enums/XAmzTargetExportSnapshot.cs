using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetExportSnapshot>))]
public sealed class XAmzTargetExportSnapshot : OpenStringEnum<XAmzTargetExportSnapshot>
{
    private XAmzTargetExportSnapshot(string value) : base(value)
    {
    }

    public static readonly XAmzTargetExportSnapshot KinesisAnalytics20180523ExportSnapshot = new(
        "KinesisAnalytics_20180523.ExportSnapshot");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523ExportSnapshot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KinesisAnalytics20180523ExportSnapshot => onKinesisAnalytics20180523ExportSnapshot(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523ExportSnapshot, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523ExportSnapshot) onKinesisAnalytics20180523ExportSnapshot();
        else otherwise(Value);
    }
}
