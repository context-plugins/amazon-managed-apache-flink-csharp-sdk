using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record InputUpdate
{
    /// <summary>
    /// The input ID of the application input to be updated.
    /// </summary>
    [JsonPropertyName("InputId")]
    public required string InputId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name prefix for in-application streams that Kinesis Data Analytics creates for the specific streaming source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NamePrefixUpdate")]
    public string? NamePrefixUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputProcessingConfigurationUpdate")]
    public InputProcessingConfigurationUpdate? InputProcessingConfigurationUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KinesisStreamsInputUpdate")]
    public KinesisStreamsInputUpdate? KinesisStreamsInputUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KinesisFirehoseInputUpdate")]
    public KinesisFirehoseInputUpdate? KinesisFirehoseInputUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputSchemaUpdate")]
    public InputSchemaUpdate? InputSchemaUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputParallelismUpdate")]
    public InputParallelismUpdate? InputParallelismUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
