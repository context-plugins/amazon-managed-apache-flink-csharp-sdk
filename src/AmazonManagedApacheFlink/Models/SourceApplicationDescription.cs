using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record SourceApplicationDescription
{
    [JsonPropertyName("ApplicationName")]
    public required string ApplicationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp that indicates when the source application was created.
    /// </summary>
    [JsonPropertyName("ApplicationCreationTimestamp")]
    public required DateTimeOffset ApplicationCreationTimestamp { get; init; }

    /// <summary>
    /// The version ID of the source application when the snapshot was created.
    /// </summary>
    [JsonPropertyName("ApplicationVersionId")]
    public required int ApplicationVersionId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
