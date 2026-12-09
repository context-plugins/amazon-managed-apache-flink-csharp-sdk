using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record KinesisStreamsOutputUpdate
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Kinesis data stream where you want to write the output.
    /// </summary>
    [JsonPropertyName("ResourceARNUpdate")]
    public required string ResourceArnUpdate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
