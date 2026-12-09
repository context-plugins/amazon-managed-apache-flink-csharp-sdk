using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record InputParallelismUpdate
{
    /// <summary>
    /// The number of in-application streams to create for the specified streaming source.
    /// </summary>
    [JsonPropertyName("CountUpdate")]
    public required int CountUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
