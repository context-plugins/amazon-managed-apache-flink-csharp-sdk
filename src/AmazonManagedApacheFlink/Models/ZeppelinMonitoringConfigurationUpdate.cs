using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record ZeppelinMonitoringConfigurationUpdate
{
    /// <summary>
    /// Updates to the logging level for Apache Zeppelin within a Managed Service for Apache Flink Studio notebook.
    /// </summary>
    [JsonPropertyName("LogLevelUpdate")]
    public required LogLevelUpdateZeppelinMonitoringConfigurationUpdate LogLevelUpdate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
