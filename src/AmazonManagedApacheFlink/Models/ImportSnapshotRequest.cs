using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record ImportSnapshotRequest
{
    /// <summary>
    /// The name of the enhanced snapshot. The name must be unique among the snapshots in your account and Region. You can't reuse the name of an existing snapshot, including a snapshot in the FAILED status, until you delete that snapshot. Names that begin with SYSTEMSNAPSHOT are reserved.
    /// </summary>
    [JsonPropertyName("SnapshotName")]
    public required string SnapshotName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("ImportSourceConfiguration")]
    public required ImportSourceConfiguration ImportSourceConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationEncryptionConfiguration")]
    public SnapshotEncryptionConfiguration? DestinationEncryptionConfiguration { get; init; }

    /// <summary>
    /// A summary description of the snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotDescription")]
    public string? SnapshotDescription { get; init; }

    /// <summary>
    /// The format of the snapshot being imported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotFormat")]
    public SnapshotFormat? SnapshotFormat { get; init; }

    /// <summary>
    /// A list of one or more tags to assign to the snapshot. A tag is a key-value pair that identifies a snapshot. For more information, see Using Tagging.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ImportSnapshotRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SnapshotName.ValueEquals(other.SnapshotName)
            && ImportSourceConfiguration.ValueEquals(other.ImportSourceConfiguration)
            && DestinationEncryptionConfiguration.ValueEquals(other.DestinationEncryptionConfiguration)
            && SnapshotDescription.ValueEquals(other.SnapshotDescription)
            && SnapshotFormat.ValueEquals(other.SnapshotFormat)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SnapshotName);
        hash.AddValue(ImportSourceConfiguration);
        hash.AddValue(DestinationEncryptionConfiguration);
        hash.AddValue(SnapshotDescription);
        hash.AddValue(SnapshotFormat);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
