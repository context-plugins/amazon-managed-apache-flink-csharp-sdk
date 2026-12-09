using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Describes whether to use the default CloudWatch logging configuration for an application.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConfigurationTypeMonitoringConfigurationDescription>))]
public sealed class ConfigurationTypeMonitoringConfigurationDescription : OpenStringEnum<ConfigurationTypeMonitoringConfigurationDescription>
{
    private ConfigurationTypeMonitoringConfigurationDescription(string value) : base(value)
    {
    }

    public static readonly ConfigurationTypeMonitoringConfigurationDescription Default = new("DEFAULT");

    public static readonly ConfigurationTypeMonitoringConfigurationDescription Custom = new("CUSTOM");

    public TResult Match<TResult>(Func<TResult> onDefault, Func<TResult> onCustom, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onCustom, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
