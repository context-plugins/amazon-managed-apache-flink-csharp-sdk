using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Describes updates to whether the application uses the default parallelism for the Managed Service for Apache Flink service, or if a custom parallelism is used. You must set this property to CUSTOM in order to change your application's AutoScalingEnabled, Parallelism, or ParallelismPerKPU properties.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConfigurationTypeUpdateParallelismConfigurationUpdate>))]
public sealed class ConfigurationTypeUpdateParallelismConfigurationUpdate : OpenStringEnum<ConfigurationTypeUpdateParallelismConfigurationUpdate>
{
    private ConfigurationTypeUpdateParallelismConfigurationUpdate(string value) : base(value)
    {
    }

    public static readonly ConfigurationTypeUpdateParallelismConfigurationUpdate Default = new("DEFAULT");

    public static readonly ConfigurationTypeUpdateParallelismConfigurationUpdate Custom = new("CUSTOM");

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
