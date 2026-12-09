using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record ApplicationMaintenanceConfigurationUpdate
{
    /// <summary>
    /// The updated start time for the maintenance window.
    /// </summary>
    [JsonPropertyName("ApplicationMaintenanceWindowStartTimeUpdate")]
    public required string ApplicationMaintenanceWindowStartTimeUpdate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
