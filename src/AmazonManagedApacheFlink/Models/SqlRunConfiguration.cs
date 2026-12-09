using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record SqlRunConfiguration
{
    /// <summary>
    /// The input source ID. You can get this ID by calling the DescribeApplication operation.
    /// </summary>
    [JsonPropertyName("InputId")]
    public required string InputId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("InputStartingPositionConfiguration")]
    public required InputStartingPositionConfiguration InputStartingPositionConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
