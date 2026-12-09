using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Describes updates to the verbosity of the CloudWatch Logs for an application.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogLevelUpdate>))]
public sealed class LogLevelUpdate : OpenStringEnum<LogLevelUpdate>
{
    private LogLevelUpdate(string value) : base(value)
    {
    }

    public static readonly LogLevelUpdate Info = new("INFO");

    public static readonly LogLevelUpdate Warn = new("WARN");

    public static readonly LogLevelUpdate Error = new("ERROR");

    public static readonly LogLevelUpdate Debug = new("DEBUG");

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
