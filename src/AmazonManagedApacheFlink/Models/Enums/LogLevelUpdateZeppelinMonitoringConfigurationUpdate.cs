using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Updates to the logging level for Apache Zeppelin within a Managed Service for Apache Flink Studio notebook.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogLevelUpdateZeppelinMonitoringConfigurationUpdate>))]
public sealed class LogLevelUpdateZeppelinMonitoringConfigurationUpdate : OpenStringEnum<LogLevelUpdateZeppelinMonitoringConfigurationUpdate>
{
    private LogLevelUpdateZeppelinMonitoringConfigurationUpdate(string value) : base(value)
    {
    }

    public static readonly LogLevelUpdateZeppelinMonitoringConfigurationUpdate Info = new("INFO");

    public static readonly LogLevelUpdateZeppelinMonitoringConfigurationUpdate Warn = new("WARN");

    public static readonly LogLevelUpdateZeppelinMonitoringConfigurationUpdate Error = new("ERROR");

    public static readonly LogLevelUpdateZeppelinMonitoringConfigurationUpdate Debug = new("DEBUG");

    public TResult Match<TResult>(Func<TResult> onInfo,
        Func<TResult> onWarn,
        Func<TResult> onError,
        Func<TResult> onDebug,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Info => onInfo(),
            _ when this == Warn => onWarn(),
            _ when this == Error => onError(),
            _ when this == Debug => onDebug(),
            _ => otherwise(Value)
        };

    public void Match(Action onInfo, Action onWarn, Action onError, Action onDebug, Action<string> otherwise)
    {
        if (this == Info) onInfo();
        else if (this == Warn) onWarn();
        else if (this == Error) onError();
        else if (this == Debug) onDebug();
        else otherwise(Value);
    }
}
