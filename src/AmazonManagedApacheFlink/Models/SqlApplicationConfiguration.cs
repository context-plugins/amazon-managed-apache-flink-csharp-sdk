using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record SqlApplicationConfiguration
{
    /// <summary>
    /// The array of Input objects describing the input streams used by the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Inputs")]
    public IReadOnlyList<Input>? Inputs { get; init; }

    /// <summary>
    /// The array of Output objects describing the destination streams used by the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Outputs")]
    public IReadOnlyList<Output>? Outputs { get; init; }

    /// <summary>
    /// The array of ReferenceDataSource objects describing the reference data sources used by the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReferenceDataSources")]
    public IReadOnlyList<ReferenceDataSource>? ReferenceDataSources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SqlApplicationConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Inputs.ValueEquals(other.Inputs)
            && Outputs.ValueEquals(other.Outputs)
            && ReferenceDataSources.ValueEquals(other.ReferenceDataSources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Inputs);
        hash.AddValue(Outputs);
        hash.AddValue(ReferenceDataSources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
