using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record DestinationSchema
{
    /// <summary>
    /// Specifies the format of the records on the output stream.
    /// </summary>
    [JsonPropertyName("RecordFormatType")]
    public required RecordFormatTypeDestinationSchema RecordFormatType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
