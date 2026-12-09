using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record CloudWatchLoggingOptionUpdate
{
    /// <summary>
    /// The ID of the CloudWatch logging option to update
    /// </summary>
    [JsonPropertyName("CloudWatchLoggingOptionId")]
    public required string CloudWatchLoggingOptionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the CloudWatch log to receive application messages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogStreamARNUpdate")]
    public string? LogStreamArnUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
