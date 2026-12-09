using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record ImportSourceConfiguration
{
    /// <summary>
    /// The type of the source location. The only supported value is S3.
    /// </summary>
    [JsonPropertyName("SourceType")]
    public string SourceType { get; } = "S3";

    /// <summary>
    /// The ARN of the IAM role that Managed Service for Apache Flink assumes to read the savepoint data from the source location. For information about the permissions that this role requires, see Import and export.
    /// </summary>
    [JsonPropertyName("ImportRoleArn")]
    public required string ImportRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceEncryptionConfiguration")]
    public SnapshotEncryptionConfiguration? SourceEncryptionConfiguration { get; init; }

    [JsonPropertyName("SourceS3PrefixLocation")]
    public required S3PrefixLocation SourceS3PrefixLocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
