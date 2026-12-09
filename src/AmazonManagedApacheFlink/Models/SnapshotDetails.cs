using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record SnapshotDetails
{
    /// <summary>
    /// The identifier for the application snapshot.
    /// </summary>
    [JsonPropertyName("SnapshotName")]
    public required string SnapshotName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the application snapshot.
    /// </summary>
    [JsonPropertyName("SnapshotStatus")]
    public required SnapshotStatus SnapshotStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current application version ID when the snapshot was created.
    /// </summary>
    [JsonPropertyName("ApplicationVersionId")]
    public required int ApplicationVersionId { get; init; }

    /// <summary>
    /// The timestamp of the application snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotCreationTimestamp")]
    public DateTimeOffset? SnapshotCreationTimestamp { get; init; }

    /// <summary>
    /// The Flink Runtime for the application snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuntimeEnvironment")]
    public RuntimeEnvironmentSnapshotDetails? RuntimeEnvironment { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationEncryptionConfigurationDescription")]
    public ApplicationEncryptionConfigurationDescription? ApplicationEncryptionConfigurationDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
