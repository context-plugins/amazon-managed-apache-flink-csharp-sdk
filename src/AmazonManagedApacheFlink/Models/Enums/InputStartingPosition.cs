using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// The starting position on the stream. NOW - Start reading just after the most recent record in the stream, and start at the request timestamp that the customer issued. TRIM_HORIZON - Start reading at the last untrimmed record in the stream, which is the oldest record available in the stream. This option is not available for an Amazon Kinesis Data Firehose delivery stream. LAST_STOPPED_POINT - Resume reading from where the application last stopped reading.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InputStartingPosition>))]
public sealed class InputStartingPosition : OpenStringEnum<InputStartingPosition>
{
    private InputStartingPosition(string value) : base(value)
    {
    }

    public static readonly InputStartingPosition Now = new("NOW");

    public static readonly InputStartingPosition TrimHorizon = new("TRIM_HORIZON");

    public static readonly InputStartingPosition LastStoppedPoint = new("LAST_STOPPED_POINT");

    public TResult Match<TResult>(Func<TResult> onNow,
        Func<TResult> onTrimHorizon,
        Func<TResult> onLastStoppedPoint,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Now => onNow(),
            _ when this == TrimHorizon => onTrimHorizon(),
            _ when this == LastStoppedPoint => onLastStoppedPoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onNow, Action onTrimHorizon, Action onLastStoppedPoint, Action<string> otherwise)
    {
        if (this == Now) onNow();
        else if (this == TrimHorizon) onTrimHorizon();
        else if (this == LastStoppedPoint) onLastStoppedPoint();
        else otherwise(Value);
    }
}
