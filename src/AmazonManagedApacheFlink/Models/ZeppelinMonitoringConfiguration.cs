using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record ZeppelinMonitoringConfiguration
{
    /// <summary>
    /// The verbosity of the CloudWatch Logs for an application.
    /// </summary>
    [JsonPropertyName("LogLevel")]
    public required LogLevelZeppelinMonitoringConfiguration LogLevel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
