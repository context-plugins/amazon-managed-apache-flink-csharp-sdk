using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record KinesisStreamsInputUpdate
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the input Kinesis data stream to read.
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
