using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record ApplicationEncryptionConfigurationUpdate
{
    /// <summary>
    /// The key ARN, key ID, alias ARN, or alias name of the KMS key to be used for encryption at rest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyIdUpdate")]
    public string? KeyIdUpdate { get; init; }

    /// <summary>
    /// Specifies the type of key to be used for encryption at rest.
    /// </summary>
    [JsonPropertyName("KeyTypeUpdate")]
    public required KeyTypeUpdate KeyTypeUpdate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
