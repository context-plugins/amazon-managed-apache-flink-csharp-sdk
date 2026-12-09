using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record CloudWatchLoggingOption
{
    /// <summary>
    /// The ARN of the CloudWatch log to receive application messages.
    /// </summary>
    [JsonPropertyName("LogStreamARN")]
    public required string LogStreamArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
