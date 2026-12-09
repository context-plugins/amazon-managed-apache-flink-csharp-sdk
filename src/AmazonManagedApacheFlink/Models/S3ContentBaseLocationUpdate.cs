using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record S3ContentBaseLocationUpdate
{
    /// <summary>
    /// The updated Amazon Resource Name (ARN) of the S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BucketARNUpdate")]
    public string? BucketArnUpdate { get; init; }

    /// <summary>
    /// The updated S3 bucket path.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BasePathUpdate")]
    public string? BasePathUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
