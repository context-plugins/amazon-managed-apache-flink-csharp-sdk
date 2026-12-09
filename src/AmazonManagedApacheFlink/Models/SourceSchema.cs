using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record SourceSchema
{
    [JsonPropertyName("RecordFormat")]
    public required RecordFormat RecordFormat
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the encoding of the records in the streaming source. For example, UTF-8.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecordEncoding")]
    public string? RecordEncoding { get; init; }

    /// <summary>
    /// A list of RecordColumn objects.
    /// </summary>
    [JsonPropertyName("RecordColumns")]
    public required IReadOnlyList<RecordColumn> RecordColumns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SourceSchema? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecordFormat.ValueEquals(other.RecordFormat)
            && RecordEncoding.ValueEquals(other.RecordEncoding)
            && RecordColumns.ValueEquals(other.RecordColumns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecordFormat);
        hash.AddValue(RecordEncoding);
        hash.AddValue(RecordColumns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
