using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record S3PrefixLocation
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
    /// The key prefix in the Amazon S3 bucket.
    /// </summary>
    [JsonPropertyName("KeyPrefix")]
    public required string KeyPrefix
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
