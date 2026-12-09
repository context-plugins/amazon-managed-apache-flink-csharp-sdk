using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record SqlApplicationConfigurationUpdate
{
    /// <summary>
    /// The array of InputUpdate objects describing the new input streams used by the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputUpdates")]
    public IReadOnlyList<InputUpdate>? InputUpdates { get; init; }

    /// <summary>
    /// The array of OutputUpdate objects describing the new destination streams used by the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputUpdates")]
    public IReadOnlyList<OutputUpdate>? OutputUpdates { get; init; }

    /// <summary>
    /// The array of ReferenceDataSourceUpdate objects describing the new reference data sources used by the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReferenceDataSourceUpdates")]
    public IReadOnlyList<ReferenceDataSourceUpdate>? ReferenceDataSourceUpdates { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SqlApplicationConfigurationUpdate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InputUpdates.ValueEquals(other.InputUpdates)
            && OutputUpdates.ValueEquals(other.OutputUpdates)
            && ReferenceDataSourceUpdates.ValueEquals(other.ReferenceDataSourceUpdates)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InputUpdates);
        hash.AddValue(OutputUpdates);
        hash.AddValue(ReferenceDataSourceUpdates);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
