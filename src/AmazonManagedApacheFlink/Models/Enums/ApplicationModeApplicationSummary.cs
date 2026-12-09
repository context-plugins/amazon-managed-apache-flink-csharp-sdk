using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// For a Managed Service for Apache Flink application, the mode is STREAMING. For a Managed Service for Apache Flink Studio notebook, it is INTERACTIVE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApplicationModeApplicationSummary>))]
public sealed class ApplicationModeApplicationSummary : OpenStringEnum<ApplicationModeApplicationSummary>
{
    private ApplicationModeApplicationSummary(string value) : base(value)
    {
    }

    public static readonly ApplicationModeApplicationSummary Streaming = new("STREAMING");

    public static readonly ApplicationModeApplicationSummary Interactive = new("INTERACTIVE");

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
