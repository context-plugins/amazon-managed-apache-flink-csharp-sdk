using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record ApplicationEncryptionConfigurationDescription
{
    /// <summary>
    /// The key ARN, key ID, alias ARN, or alias name of the KMS key used for encryption at rest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyId")]
    public string? KeyId { get; init; }

    /// <summary>
    /// Specifies the type of key used for encryption at rest.
    /// </summary>
    [JsonPropertyName("KeyType")]
    public required KeyType KeyType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
