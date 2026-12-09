using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record CatalogConfigurationDescription
{
    [JsonPropertyName("GlueDataCatalogConfigurationDescription")]
    public required GlueDataCatalogConfigurationDescription GlueDataCatalogConfigurationDescription
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
