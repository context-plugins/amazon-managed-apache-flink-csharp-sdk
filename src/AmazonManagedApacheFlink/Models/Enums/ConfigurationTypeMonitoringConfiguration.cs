using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Describes whether to use the default CloudWatch logging configuration for an application. You must set this property to CUSTOM in order to set the LogLevel or MetricsLevel parameters.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConfigurationTypeMonitoringConfiguration>))]
public sealed class ConfigurationTypeMonitoringConfiguration : OpenStringEnum<ConfigurationTypeMonitoringConfiguration>
{
    private ConfigurationTypeMonitoringConfiguration(string value) : base(value)
    {
    }

    public static readonly ConfigurationTypeMonitoringConfiguration Default = new("DEFAULT");

    public static readonly ConfigurationTypeMonitoringConfiguration Custom = new("CUSTOM");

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
