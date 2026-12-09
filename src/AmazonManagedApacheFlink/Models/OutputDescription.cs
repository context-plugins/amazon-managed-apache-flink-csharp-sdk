using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record OutputDescription
{
    /// <summary>
    /// A unique identifier for the output configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputId")]
    public string? OutputId { get; init; }

    /// <summary>
    /// The name of the in-application stream that is configured as output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KinesisStreamsOutputDescription")]
    public KinesisStreamsOutputDescription? KinesisStreamsOutputDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KinesisFirehoseOutputDescription")]
    public KinesisFirehoseOutputDescription? KinesisFirehoseOutputDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LambdaOutputDescription")]
    public LambdaOutputDescription? LambdaOutputDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationSchema")]
    public DestinationSchema? DestinationSchema { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
