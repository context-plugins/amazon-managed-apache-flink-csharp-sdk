using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRollbackApplication>))]
public sealed class XAmzTargetRollbackApplication : OpenStringEnum<XAmzTargetRollbackApplication>
{
    private XAmzTargetRollbackApplication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRollbackApplication KinesisAnalytics20180523RollbackApplication = new(
        "KinesisAnalytics_20180523.RollbackApplication");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523RollbackApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523RollbackApplication => onKinesisAnalytics20180523RollbackApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523RollbackApplication, Action<string> otherwise)
    {
        if (this == KinesisAnalytics20180523RollbackApplication) onKinesisAnalytics20180523RollbackApplication();
        else otherwise(Value);
    }
}
