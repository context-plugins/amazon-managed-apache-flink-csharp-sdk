using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteApplicationReferenceDataSource>))]
public sealed class XAmzTargetDeleteApplicationReferenceDataSource : OpenStringEnum<XAmzTargetDeleteApplicationReferenceDataSource>
{
    private XAmzTargetDeleteApplicationReferenceDataSource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteApplicationReferenceDataSource KinesisAnalytics20180523DeleteApplicationReferenceDataSource = new(
        "KinesisAnalytics_20180523.DeleteApplicationReferenceDataSource");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523DeleteApplicationReferenceDataSource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523DeleteApplicationReferenceDataSource => onKinesisAnalytics20180523DeleteApplicationReferenceDataSource(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523DeleteApplicationReferenceDataSource, Action<string> otherwise)
    {
        if (this ==
            KinesisAnalytics20180523DeleteApplicationReferenceDataSource) onKinesisAnalytics20180523DeleteApplicationReferenceDataSource();
        else otherwise(Value);
    }
}
