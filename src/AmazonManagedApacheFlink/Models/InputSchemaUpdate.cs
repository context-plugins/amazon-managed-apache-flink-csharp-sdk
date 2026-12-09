using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record InputSchemaUpdate
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecordFormatUpdate")]
    public RecordFormat? RecordFormatUpdate { get; init; }

    /// <summary>
    /// Specifies the encoding of the records in the streaming source; for example, UTF-8.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecordEncodingUpdate")]
    public string? RecordEncodingUpdate { get; init; }

    /// <summary>
    /// A list of RecordColumn objects. Each object describes the mapping of the streaming source element to the corresponding column in the in-application stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecordColumnUpdates")]
    public IReadOnlyList<RecordColumn>? RecordColumnUpdates { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InputSchemaUpdate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecordFormatUpdate.ValueEquals(other.RecordFormatUpdate)
            && RecordEncodingUpdate.ValueEquals(other.RecordEncodingUpdate)
            && RecordColumnUpdates.ValueEquals(other.RecordColumnUpdates)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecordFormatUpdate);
        hash.AddValue(RecordEncodingUpdate);
        hash.AddValue(RecordColumnUpdates);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
