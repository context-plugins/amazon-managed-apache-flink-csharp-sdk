using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record GlueDataCatalogConfigurationDescription
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the database.
    /// </summary>
    [JsonPropertyName("DatabaseARN")]
    public required string DatabaseArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
