using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateApplicationMaintenanceConfiguration>))]
public sealed class XAmzTargetUpdateApplicationMaintenanceConfiguration : OpenStringEnum<XAmzTargetUpdateApplicationMaintenanceConfiguration>
{
    private XAmzTargetUpdateApplicationMaintenanceConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateApplicationMaintenanceConfiguration KinesisAnalytics20180523UpdateApplicationMaintenanceConfiguration = new(
        "KinesisAnalytics_20180523.UpdateApplicationMaintenanceConfiguration");

    public TResult Match<TResult>(Func<TResult> onKinesisAnalytics20180523UpdateApplicationMaintenanceConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                KinesisAnalytics20180523UpdateApplicationMaintenanceConfiguration => onKinesisAnalytics20180523UpdateApplicationMaintenanceConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onKinesisAnalytics20180523UpdateApplicationMaintenanceConfiguration,
        Action<string> otherwise)
    {
        if (this ==
            KinesisAnalytics20180523UpdateApplicationMaintenanceConfiguration) onKinesisAnalytics20180523UpdateApplicationMaintenanceConfiguration();
        else otherwise(Value);
    }
}
