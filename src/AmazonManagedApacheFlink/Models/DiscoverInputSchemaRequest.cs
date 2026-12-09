using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record DiscoverInputSchemaRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the streaming source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceARN")]
    public string? ResourceArn { get; init; }

    /// <summary>
    /// The ARN of the role that is used to access the streaming source.
    /// </summary>
    [JsonPropertyName("ServiceExecutionRole")]
    public required string ServiceExecutionRole
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputStartingPositionConfiguration")]
    public InputStartingPositionConfiguration? InputStartingPositionConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3Configuration")]
    public S3Configuration? S3Configuration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputProcessingConfiguration")]
    public InputProcessingConfiguration? InputProcessingConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
