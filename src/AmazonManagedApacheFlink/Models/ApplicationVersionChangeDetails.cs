using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record ApplicationVersionChangeDetails
{
    /// <summary>
    /// The new version that the application was updated to.
    /// </summary>
    [JsonPropertyName("ApplicationVersionUpdatedFrom")]
    public required int ApplicationVersionUpdatedFrom { get; init; }

    /// <summary>
    /// The version that the operation execution applied to the applicartion.
    /// </summary>
    [JsonPropertyName("ApplicationVersionUpdatedTo")]
    public required int ApplicationVersionUpdatedTo { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
