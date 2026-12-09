using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record RollbackApplicationRequest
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
    /// The current application version ID. You can retrieve the application version ID using DescribeApplication.
    /// </summary>
    [JsonPropertyName("CurrentApplicationVersionId")]
    public required int CurrentApplicationVersionId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
