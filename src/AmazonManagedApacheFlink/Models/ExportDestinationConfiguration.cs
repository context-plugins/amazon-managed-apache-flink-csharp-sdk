using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record ExportDestinationConfiguration
{
    /// <summary>
    /// The type of the destination location. The only supported value is S3.
    /// </summary>
    [JsonPropertyName("DestinationType")]
    public string DestinationType { get; } = "S3";

    /// <summary>
    /// The ARN of the IAM role that Managed Service for Apache Flink assumes to write the snapshot data to the destination location. For information about the permissions that this role requires, see Import and export.
    /// </summary>
    [JsonPropertyName("ExportRoleArn")]
    public required string ExportRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationEncryptionConfiguration")]
    public SnapshotEncryptionConfiguration? DestinationEncryptionConfiguration { get; init; }

    [JsonPropertyName("DestinationS3PrefixLocation")]
    public required S3PrefixLocation DestinationS3PrefixLocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
