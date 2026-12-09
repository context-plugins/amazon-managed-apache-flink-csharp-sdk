using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record SqlApplicationConfigurationDescription
{
    /// <summary>
    /// The array of InputDescription objects describing the input streams used by the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputDescriptions")]
    public IReadOnlyList<InputDescription>? InputDescriptions { get; init; }

    /// <summary>
    /// The array of OutputDescription objects describing the destination streams used by the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputDescriptions")]
    public IReadOnlyList<OutputDescription>? OutputDescriptions { get; init; }

    /// <summary>
    /// The array of ReferenceDataSourceDescription objects describing the reference data sources used by the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReferenceDataSourceDescriptions")]
    public IReadOnlyList<ReferenceDataSourceDescription>? ReferenceDataSourceDescriptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SqlApplicationConfigurationDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InputDescriptions.ValueEquals(other.InputDescriptions)
            && OutputDescriptions.ValueEquals(other.OutputDescriptions)
            && ReferenceDataSourceDescriptions.ValueEquals(other.ReferenceDataSourceDescriptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InputDescriptions);
        hash.AddValue(OutputDescriptions);
        hash.AddValue(ReferenceDataSourceDescriptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
