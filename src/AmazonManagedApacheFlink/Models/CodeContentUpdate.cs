using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record CodeContentUpdate
{
    /// <summary>
    /// Describes an update to the text code for an application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TextContentUpdate")]
    public string? TextContentUpdate { get; init; }

    /// <summary>
    /// Describes an update to the zipped code for an application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZipFileContentUpdate")]
    public string? ZipFileContentUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3ContentLocationUpdate")]
    public S3ContentLocationUpdate? S3ContentLocationUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
