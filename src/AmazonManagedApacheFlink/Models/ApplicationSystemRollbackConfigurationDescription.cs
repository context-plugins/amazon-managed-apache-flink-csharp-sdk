using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record ApplicationSystemRollbackConfigurationDescription
{
    /// <summary>
    /// Describes whether system rollbacks are enabled for a Managed Service for Apache Flink application.
    /// </summary>
    [JsonPropertyName("RollbackEnabled")]
    public required bool RollbackEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
