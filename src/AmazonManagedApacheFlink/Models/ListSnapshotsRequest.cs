using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record ListSnapshotsRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceApplicationName")]
    public string? SourceApplicationName { get; init; }

    /// <summary>
    /// Use this parameter to list only the snapshots with the specified initiator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotInitiator")]
    public SnapshotInitiatorListSnapshotsRequest? SnapshotInitiator { get; init; }

    /// <summary>
    /// Use this parameter to list only the snapshots that were created by the specified operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotInitiatorOperation")]
    public SnapshotInitiatorOperationListSnapshotsRequest? SnapshotInitiatorOperation { get; init; }

    /// <summary>
    /// Use this parameter to list only the snapshots with the specified status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotStatus")]
    public SnapshotStatusListSnapshotsRequest? SnapshotStatus { get; init; }

    /// <summary>
    /// The maximum number of snapshots to list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Limit")]
    public int? Limit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
