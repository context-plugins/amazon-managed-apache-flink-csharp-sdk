using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record InputDescription
{
    /// <summary>
    /// The input ID that is associated with the application input. This is the ID that Kinesis Data Analytics assigns to each input configuration that you add to your application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputId")]
    public string? InputId { get; init; }

    /// <summary>
    /// The in-application name prefix.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NamePrefix")]
    public string? NamePrefix { get; init; }

    /// <summary>
    /// Returns the in-application stream names that are mapped to the stream source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InAppStreamNames")]
    public IReadOnlyList<string>? InAppStreamNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputProcessingConfigurationDescription")]
    public InputProcessingConfigurationDescription? InputProcessingConfigurationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KinesisStreamsInputDescription")]
    public KinesisStreamsInputDescription? KinesisStreamsInputDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KinesisFirehoseInputDescription")]
    public KinesisFirehoseInputDescription? KinesisFirehoseInputDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputSchema")]
    public SourceSchema? InputSchema { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputParallelism")]
    public InputParallelism? InputParallelism { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputStartingPositionConfiguration")]
    public InputStartingPositionConfiguration? InputStartingPositionConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InputDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InputId.ValueEquals(other.InputId)
            && NamePrefix.ValueEquals(other.NamePrefix)
            && InAppStreamNames.ValueEquals(other.InAppStreamNames)
            && InputProcessingConfigurationDescription.ValueEquals(other.InputProcessingConfigurationDescription)
            && KinesisStreamsInputDescription.ValueEquals(other.KinesisStreamsInputDescription)
            && KinesisFirehoseInputDescription.ValueEquals(other.KinesisFirehoseInputDescription)
            && InputSchema.ValueEquals(other.InputSchema)
            && InputParallelism.ValueEquals(other.InputParallelism)
            && InputStartingPositionConfiguration.ValueEquals(other.InputStartingPositionConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InputId);
        hash.AddValue(NamePrefix);
        hash.AddValue(InAppStreamNames);
        hash.AddValue(InputProcessingConfigurationDescription);
        hash.AddValue(KinesisStreamsInputDescription);
        hash.AddValue(KinesisFirehoseInputDescription);
        hash.AddValue(InputSchema);
        hash.AddValue(InputParallelism);
        hash.AddValue(InputStartingPositionConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
