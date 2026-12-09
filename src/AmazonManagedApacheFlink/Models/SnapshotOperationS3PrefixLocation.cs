using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record SnapshotOperationS3PrefixLocation
{
    /// <summary>
    /// The ARN of the Amazon S3 bucket.
    /// </summary>
    [JsonPropertyName("BucketARN")]
    public required string BucketArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The key prefix in the Amazon S3 bucket that you specified in the request.
    /// </summary>
    [JsonPropertyName("KeyPrefix")]
    public required string KeyPrefix
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The full key prefix that the exported snapshot data was written to. This value includes the unique prefix that Managed Service for Apache Flink appends to KeyPrefix. This field is present only after an ExportSnapshot operation completes successfully.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExportedPrefix")]
    public string? ExportedPrefix { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
