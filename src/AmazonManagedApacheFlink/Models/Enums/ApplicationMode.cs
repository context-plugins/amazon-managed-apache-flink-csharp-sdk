using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// To create a Managed Service for Apache Flink Studio notebook, you must set the mode to INTERACTIVE. However, for a Managed Service for Apache Flink application, the mode is optional.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApplicationMode>))]
public sealed class ApplicationMode : OpenStringEnum<ApplicationMode>
{
    private ApplicationMode(string value) : base(value)
    {
    }

    public static readonly ApplicationMode Streaming = new("STREAMING");

    public static readonly ApplicationMode Interactive = new("INTERACTIVE");

    public TResult Match<TResult>(Func<TResult> onStreaming,
        Func<TResult> onInteractive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Streaming => onStreaming(),
            _ when this == Interactive => onInteractive(),
            _ => otherwise(Value)
        };

    public void Match(Action onStreaming, Action onInteractive, Action<string> otherwise)
    {
        if (this == Streaming) onStreaming();
        else if (this == Interactive) onInteractive();
        else otherwise(Value);
    }
}
