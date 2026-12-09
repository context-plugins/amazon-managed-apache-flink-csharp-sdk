using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record DeleteApplicationInputProcessingConfigurationRequest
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
    /// The application version. You can use the DescribeApplication operation to get the current application version. If the version specified is not the current version, the ConcurrentModificationException is returned.
    /// </summary>
    [JsonPropertyName("CurrentApplicationVersionId")]
    public required int CurrentApplicationVersionId { get; init; }

    /// <summary>
    /// The ID of the input configuration from which to delete the input processing configuration. You can get a list of the input IDs for an application by using the DescribeApplication operation.
    /// </summary>
    [JsonPropertyName("InputId")]
    public required string InputId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
