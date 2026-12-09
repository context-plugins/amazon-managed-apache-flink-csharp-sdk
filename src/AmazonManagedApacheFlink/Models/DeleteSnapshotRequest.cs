using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record DeleteSnapshotRequest
{
    /// <summary>
    /// The name of the enhanced snapshot to delete.
    /// </summary>
    [JsonPropertyName("SnapshotName")]
    public required string SnapshotName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The creation timestamp of the enhanced snapshot to delete. Use the DescribeSnapshot operation to get this value.
    /// </summary>
    [JsonPropertyName("SnapshotCreationTimestamp")]
    public required DateTimeOffset SnapshotCreationTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
