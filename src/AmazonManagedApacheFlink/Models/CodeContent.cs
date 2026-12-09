using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record CodeContent
{
    /// <summary>
    /// The text-format code for a Managed Service for Apache Flink application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TextContent")]
    public string? TextContent { get; init; }

    /// <summary>
    /// The zip-format code for a Managed Service for Apache Flink application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZipFileContent")]
    public string? ZipFileContent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3ContentLocation")]
    public S3ContentLocation? S3ContentLocation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
