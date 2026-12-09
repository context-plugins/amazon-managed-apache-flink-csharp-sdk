using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record MonitoringConfigurationUpdate
{
    /// <summary>
    /// Describes updates to whether to use the default CloudWatch logging configuration for an application. You must set this property to CUSTOM in order to set the LogLevel or MetricsLevel parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigurationTypeUpdate")]
    public ConfigurationTypeUpdateMonitoringConfigurationUpdate? ConfigurationTypeUpdate { get; init; }

    /// <summary>
    /// Describes updates to the granularity of the CloudWatch Logs for an application. The Parallelism level is not recommended for applications with a Parallelism over 64 due to excessive costs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricsLevelUpdate")]
    public MetricsLevelUpdate? MetricsLevelUpdate { get; init; }

    /// <summary>
    /// Describes updates to the verbosity of the CloudWatch Logs for an application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogLevelUpdate")]
    public LogLevelUpdate? LogLevelUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
