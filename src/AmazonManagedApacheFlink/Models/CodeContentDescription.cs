using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record CodeContentDescription
{
    /// <summary>
    /// The text-format code
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TextContent")]
    public string? TextContent { get; init; }

    /// <summary>
    /// The checksum that can be used to validate zip-format code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CodeMD5")]
    public string? CodeMd5 { get; init; }

    /// <summary>
    /// The size in bytes of the application code. Can be used to validate zip-format code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CodeSize")]
    public int? CodeSize { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3ApplicationCodeLocationDescription")]
    public S3ApplicationCodeLocationDescription? S3ApplicationCodeLocationDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
