using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record EnvironmentPropertyDescriptions
{
    /// <summary>
    /// Describes the execution property groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PropertyGroupDescriptions")]
    public IReadOnlyList<PropertyGroup>? PropertyGroupDescriptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EnvironmentPropertyDescriptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PropertyGroupDescriptions.ValueEquals(other.PropertyGroupDescriptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PropertyGroupDescriptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
