using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record CatalogConfigurationUpdate
{
    [JsonPropertyName("GlueDataCatalogConfigurationUpdate")]
    public required GlueDataCatalogConfigurationUpdate GlueDataCatalogConfigurationUpdate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
