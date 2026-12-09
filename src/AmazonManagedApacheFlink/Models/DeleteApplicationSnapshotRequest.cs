using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record DeleteApplicationSnapshotRequest
{
    /// <summary>
    /// The name of an existing application.
    /// </summary>
    [JsonPropertyName("ApplicationName")]
    public required string ApplicationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier for the snapshot delete.
    /// </summary>
    [JsonPropertyName("SnapshotName")]
    public required string SnapshotName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The creation timestamp of the application snapshot to delete. You can retrieve this value using or .
    /// </summary>
    [JsonPropertyName("SnapshotCreationTimestamp")]
    public required DateTimeOffset SnapshotCreationTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
