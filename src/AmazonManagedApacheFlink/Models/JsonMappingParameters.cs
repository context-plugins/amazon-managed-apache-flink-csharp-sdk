using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record JsonMappingParameters
{
    /// <summary>
    /// The path to the top-level parent that contains the records.
    /// </summary>
    [JsonPropertyName("RecordRowPath")]
    public required string RecordRowPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
