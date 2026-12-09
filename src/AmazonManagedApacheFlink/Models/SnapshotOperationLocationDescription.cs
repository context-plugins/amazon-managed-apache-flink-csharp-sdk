using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record SnapshotOperationLocationDescription
{
    /// <summary>
    /// The type of the location. The only supported value is S3.
    /// </summary>
    [JsonPropertyName("LocationType")]
    public string LocationType { get; } = "S3";

    [JsonPropertyName("S3PrefixLocation")]
    public required SnapshotOperationS3PrefixLocation S3PrefixLocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
