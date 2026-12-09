using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// The verbosity of the CloudWatch Logs for an application.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogLevelZeppelinMonitoringConfiguration>))]
public sealed class LogLevelZeppelinMonitoringConfiguration : OpenStringEnum<LogLevelZeppelinMonitoringConfiguration>
{
    private LogLevelZeppelinMonitoringConfiguration(string value) : base(value)
    {
    }

    public static readonly LogLevelZeppelinMonitoringConfiguration Info = new("INFO");

    public static readonly LogLevelZeppelinMonitoringConfiguration Warn = new("WARN");

    public static readonly LogLevelZeppelinMonitoringConfiguration Error = new("ERROR");

    public static readonly LogLevelZeppelinMonitoringConfiguration Debug = new("DEBUG");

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
