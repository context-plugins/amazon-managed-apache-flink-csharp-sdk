using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record MonitoringConfigurationDescription
{
    /// <summary>
    /// Describes whether to use the default CloudWatch logging configuration for an application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigurationType")]
    public ConfigurationTypeMonitoringConfigurationDescription? ConfigurationType { get; init; }

    /// <summary>
    /// Describes the granularity of the CloudWatch Logs for an application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricsLevel")]
    public MetricsLevelMonitoringConfigurationDescription? MetricsLevel { get; init; }

    /// <summary>
    /// Describes the verbosity of the CloudWatch Logs for an application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogLevel")]
    public LogLevelEnum? LogLevel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
