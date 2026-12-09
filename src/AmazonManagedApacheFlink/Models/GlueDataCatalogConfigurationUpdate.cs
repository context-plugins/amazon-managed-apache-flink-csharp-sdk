using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record GlueDataCatalogConfigurationUpdate
{
    /// <summary>
    /// The updated Amazon Resource Name (ARN) of the database.
    /// </summary>
    [JsonPropertyName("DatabaseARNUpdate")]
    public required string DatabaseArnUpdate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
