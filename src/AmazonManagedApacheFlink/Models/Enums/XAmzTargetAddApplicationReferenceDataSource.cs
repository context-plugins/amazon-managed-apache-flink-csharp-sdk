using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAddApplicationReferenceDataSource>))]
public sealed class XAmzTargetAddApplicationReferenceDataSource : OpenStringEnum<XAmzTargetAddApplicationReferenceDataSource>
{
    private XAmzTargetAddApplicationReferenceDataSource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAddApplicationReferenceDataSource KinesisAnalytics20180523AddApplicationReferenceDataSource = new(
        "KinesisAnalytics_20180523.AddApplicationReferenceDataSource");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523AddApplicationReferenceDataSource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523AddApplicationReferenceDataSource => onKinesisAnalytics20180523AddApplicationReferenceDataSource(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523AddApplicationReferenceDataSource, Action<string> otherwise)
    {
        if (this ==
            KinesisAnalytics20180523AddApplicationReferenceDataSource) onKinesisAnalytics20180523AddApplicationReferenceDataSource();
        else otherwise(Value);
    }
}
