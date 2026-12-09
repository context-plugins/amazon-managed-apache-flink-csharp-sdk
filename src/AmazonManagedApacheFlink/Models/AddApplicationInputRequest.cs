using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record AddApplicationInputRequest
{
    /// <summary>
    /// The name of your existing application to which you want to add the streaming source.
    /// </summary>
    [JsonPropertyName("ApplicationName")]
    public required string ApplicationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current version of your application. You must provide the ApplicationVersionID or the ConditionalToken.You can use the DescribeApplication operation to find the current application version.
    /// </summary>
    [JsonPropertyName("CurrentApplicationVersionId")]
    public required int CurrentApplicationVersionId { get; init; }

    [JsonPropertyName("Input")]
    public required Input Input
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
