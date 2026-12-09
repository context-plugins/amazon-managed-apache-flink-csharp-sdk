using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Describes whether the application uses the default parallelism for the Managed Service for Apache Flink service.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConfigurationTypeParallelismConfigurationDescription>))]
public sealed class ConfigurationTypeParallelismConfigurationDescription : OpenStringEnum<ConfigurationTypeParallelismConfigurationDescription>
{
    private ConfigurationTypeParallelismConfigurationDescription(string value) : base(value)
    {
    }

    public static readonly ConfigurationTypeParallelismConfigurationDescription Default = new("DEFAULT");

    public static readonly ConfigurationTypeParallelismConfigurationDescription Custom = new("CUSTOM");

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
