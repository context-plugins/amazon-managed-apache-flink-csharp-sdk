using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record InputParallelism
{
    /// <summary>
    /// The number of in-application streams to create.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Count")]
    public int? Count { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
