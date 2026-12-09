using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record OutputUpdate
{
    /// <summary>
    /// Identifies the specific output configuration that you want to update.
    /// </summary>
    [JsonPropertyName("OutputId")]
    public required string OutputId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If you want to specify a different in-application stream for this output configuration, use this field to specify the new in-application stream name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NameUpdate")]
    public string? NameUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KinesisStreamsOutputUpdate")]
    public KinesisStreamsOutputUpdate? KinesisStreamsOutputUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KinesisFirehoseOutputUpdate")]
    public KinesisFirehoseOutputUpdate? KinesisFirehoseOutputUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LambdaOutputUpdate")]
    public LambdaOutputUpdate? LambdaOutputUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationSchemaUpdate")]
    public DestinationSchema? DestinationSchemaUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
