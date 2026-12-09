using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record ApplicationVersionSummary
{
    /// <summary>
    /// The ID of the application version. Managed Service for Apache Flink updates the ApplicationVersionId each time you update the application.
    /// </summary>
    [JsonPropertyName("ApplicationVersionId")]
    public required int ApplicationVersionId { get; init; }

    /// <summary>
    /// The status of the application.
    /// </summary>
    [JsonPropertyName("ApplicationStatus")]
    public required ApplicationStatus ApplicationStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
