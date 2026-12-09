using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Use the STREAMING mode to create a Managed Service for Apache Flink application. To create a Managed Service for Apache Flink Studio notebook, use the INTERACTIVE mode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApplicationModeCreateApplicationRequest>))]
public sealed class ApplicationModeCreateApplicationRequest : OpenStringEnum<ApplicationModeCreateApplicationRequest>
{
    private ApplicationModeCreateApplicationRequest(string value) : base(value)
    {
    }

    public static readonly ApplicationModeCreateApplicationRequest Streaming = new("STREAMING");

    public static readonly ApplicationModeCreateApplicationRequest Interactive = new("INTERACTIVE");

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
