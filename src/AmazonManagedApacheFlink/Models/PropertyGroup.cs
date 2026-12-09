using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record PropertyGroup
{
    /// <summary>
    /// Describes the key of an application execution property key-value pair.
    /// </summary>
    [JsonPropertyName("PropertyGroupId")]
    public required string PropertyGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Describes the value of an application execution property key-value pair.
    /// </summary>
    [JsonPropertyName("PropertyMap")]
    public required IReadOnlyDictionary<string, string> PropertyMap
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PropertyGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PropertyGroupId.ValueEquals(other.PropertyGroupId)
            && PropertyMap.ValueEquals(other.PropertyMap)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PropertyGroupId);
        hash.AddValue(PropertyMap);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
