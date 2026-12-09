using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record S3ContentLocationUpdate
{
    /// <summary>
    /// The new Amazon Resource Name (ARN) for the S3 bucket containing the application code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BucketARNUpdate")]
    public string? BucketArnUpdate { get; init; }

    /// <summary>
    /// The new file key for the object containing the application code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileKeyUpdate")]
    public string? FileKeyUpdate { get; init; }

    /// <summary>
    /// The new version of the object containing the application code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ObjectVersionUpdate")]
    public string? ObjectVersionUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
