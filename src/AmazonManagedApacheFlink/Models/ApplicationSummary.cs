using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record ApplicationSummary
{
    /// <summary>
    /// The name of the application.
    /// </summary>
    [JsonPropertyName("ApplicationName")]
    public required string ApplicationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the application.
    /// </summary>
    [JsonPropertyName("ApplicationARN")]
    public required string ApplicationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the application.
    /// </summary>
    [JsonPropertyName("ApplicationStatus")]
    public required ApplicationStatus ApplicationStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Provides the current application version.
    /// </summary>
    [JsonPropertyName("ApplicationVersionId")]
    public required int ApplicationVersionId { get; init; }

    /// <summary>
    /// The runtime environment for the application.
    /// </summary>
    [JsonPropertyName("RuntimeEnvironment")]
    public required RuntimeEnvironmentEnum RuntimeEnvironment
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// For a Managed Service for Apache Flink application, the mode is STREAMING. For a Managed Service for Apache Flink Studio notebook, it is INTERACTIVE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationMode")]
    public ApplicationModeApplicationSummary? ApplicationMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
