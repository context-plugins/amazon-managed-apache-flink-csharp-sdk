using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record ReferenceDataSourceUpdate
{
    /// <summary>
    /// The ID of the reference data source that is being updated. You can use the DescribeApplication operation to get this value.
    /// </summary>
    [JsonPropertyName("ReferenceId")]
    public required string ReferenceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The in-application table name that is created by this update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableNameUpdate")]
    public string? TableNameUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3ReferenceDataSourceUpdate")]
    public S3ReferenceDataSourceUpdate? S3ReferenceDataSourceUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReferenceSchemaUpdate")]
    public SourceSchema? ReferenceSchemaUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
