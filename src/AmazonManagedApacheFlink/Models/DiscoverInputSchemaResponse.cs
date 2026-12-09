using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record DiscoverInputSchemaResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputSchema")]
    public SourceSchema? InputSchema { get; init; }

    /// <summary>
    /// An array of elements, where each element corresponds to a row in a stream record (a stream record can have more than one row).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParsedInputRecords")]
    public IReadOnlyList<IReadOnlyList<string>>? ParsedInputRecords { get; init; }

    /// <summary>
    /// The stream data that was modified by the processor specified in the InputProcessingConfiguration parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProcessedInputRecords")]
    public IReadOnlyList<string>? ProcessedInputRecords { get; init; }

    /// <summary>
    /// The raw stream data that was sampled to infer the schema.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RawInputRecords")]
    public IReadOnlyList<string>? RawInputRecords { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DiscoverInputSchemaResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InputSchema.ValueEquals(other.InputSchema)
            && ParsedInputRecords.ValueEquals(other.ParsedInputRecords)
            && ProcessedInputRecords.ValueEquals(other.ProcessedInputRecords)
            && RawInputRecords.ValueEquals(other.RawInputRecords)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InputSchema);
        hash.AddValue(ParsedInputRecords);
        hash.AddValue(ProcessedInputRecords);
        hash.AddValue(RawInputRecords);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
