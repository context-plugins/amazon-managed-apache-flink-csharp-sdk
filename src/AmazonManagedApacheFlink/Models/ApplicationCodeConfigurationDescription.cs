using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record ApplicationCodeConfigurationDescription
{
    /// <summary>
    /// Specifies whether the code content is in text or zip format.
    /// </summary>
    [JsonPropertyName("CodeContentType")]
    public required CodeContentType CodeContentType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CodeContentDescription")]
    public CodeContentDescription? CodeContentDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
