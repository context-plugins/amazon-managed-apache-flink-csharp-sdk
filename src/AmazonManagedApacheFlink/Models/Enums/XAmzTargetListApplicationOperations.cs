using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListApplicationOperations>))]
public sealed class XAmzTargetListApplicationOperations : OpenStringEnum<XAmzTargetListApplicationOperations>
{
    private XAmzTargetListApplicationOperations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListApplicationOperations KinesisAnalytics20180523ListApplicationOperations = new(
        "KinesisAnalytics_20180523.ListApplicationOperations");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523ListApplicationOperations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523ListApplicationOperations => onKinesisAnalytics20180523ListApplicationOperations(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523ListApplicationOperations, Action<string> otherwise)
    {
        if (this ==
            KinesisAnalytics20180523ListApplicationOperations) onKinesisAnalytics20180523ListApplicationOperations();
        else otherwise(Value);
    }
}
