using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record ApplicationSystemRollbackConfigurationUpdate
{
    /// <summary>
    /// Describes whether system rollbacks are enabled for a Managed Service for Apache Flink application.
    /// </summary>
    [JsonPropertyName("RollbackEnabledUpdate")]
    public required bool RollbackEnabledUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
