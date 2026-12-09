using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Describes updates to whether the application uses the default checkpointing behavior of Managed Service for Apache Flink. You must set this property to CUSTOM in order to set the CheckpointingEnabled, CheckpointInterval, or MinPauseBetweenCheckpoints parameters. If this value is set to DEFAULT, the application will use the following values, even if they are set to other values using APIs or application code: CheckpointingEnabled: true CheckpointInterval: 60000 MinPauseBetweenCheckpoints: 5000
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConfigurationTypeUpdate>))]
public sealed class ConfigurationTypeUpdate : OpenStringEnum<ConfigurationTypeUpdate>
{
    private ConfigurationTypeUpdate(string value) : base(value)
    {
    }

    public static readonly ConfigurationTypeUpdate Default = new("DEFAULT");

    public static readonly ConfigurationTypeUpdate Custom = new("CUSTOM");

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
