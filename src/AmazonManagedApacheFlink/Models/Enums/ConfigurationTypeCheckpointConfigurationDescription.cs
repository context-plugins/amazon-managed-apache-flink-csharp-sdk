using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Describes whether the application uses the default checkpointing behavior in Managed Service for Apache Flink. If this value is set to DEFAULT, the application will use the following values, even if they are set to other values using APIs or application code: CheckpointingEnabled: true CheckpointInterval: 60000 MinPauseBetweenCheckpoints: 5000
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConfigurationTypeCheckpointConfigurationDescription>))]
public sealed class ConfigurationTypeCheckpointConfigurationDescription : OpenStringEnum<ConfigurationTypeCheckpointConfigurationDescription>
{
    private ConfigurationTypeCheckpointConfigurationDescription(string value) : base(value)
    {
    }

    public static readonly ConfigurationTypeCheckpointConfigurationDescription Default = new("DEFAULT");

    public static readonly ConfigurationTypeCheckpointConfigurationDescription Custom = new("CUSTOM");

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
