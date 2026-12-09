using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record CsvMappingParameters
{
    /// <summary>
    /// The row delimiter. For example, in a CSV format, '\n' is the typical row delimiter.
    /// </summary>
    [JsonPropertyName("RecordRowDelimiter")]
    public required string RecordRowDelimiter
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The column delimiter. For example, in a CSV format, a comma (",") is the typical column delimiter.
    /// </summary>
    [JsonPropertyName("RecordColumnDelimiter")]
    public required string RecordColumnDelimiter
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
