using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Describes the verbosity of the CloudWatch Logs for an application.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogLevelEnum>))]
public sealed class LogLevelEnum : OpenStringEnum<LogLevelEnum>
{
    private LogLevelEnum(string value) : base(value)
    {
    }

    public static readonly LogLevelEnum Info = new("INFO");

    public static readonly LogLevelEnum Warn = new("WARN");

    public static readonly LogLevelEnum Error = new("ERROR");

    public static readonly LogLevelEnum Debug = new("DEBUG");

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
