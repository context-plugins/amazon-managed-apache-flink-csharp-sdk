using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record ApplicationMaintenanceConfigurationDescription
{
    /// <summary>
    /// The start time for the maintenance window.
    /// </summary>
    [JsonPropertyName("ApplicationMaintenanceWindowStartTime")]
    public required string ApplicationMaintenanceWindowStartTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The end time for the maintenance window.
    /// </summary>
    [JsonPropertyName("ApplicationMaintenanceWindowEndTime")]
    public required string ApplicationMaintenanceWindowEndTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
