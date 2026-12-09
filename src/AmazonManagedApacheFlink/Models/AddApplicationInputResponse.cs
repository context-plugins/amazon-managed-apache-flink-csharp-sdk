using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record AddApplicationInputResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationARN")]
    public string? ApplicationArn { get; init; }

    /// <summary>
    /// Provides the current application version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationVersionId")]
    public int? ApplicationVersionId { get; init; }

    /// <summary>
    /// Describes the application input configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputDescriptions")]
    public IReadOnlyList<InputDescription>? InputDescriptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddApplicationInputResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationArn.ValueEquals(other.ApplicationArn)
            && ApplicationVersionId.ValueEquals(other.ApplicationVersionId)
            && InputDescriptions.ValueEquals(other.InputDescriptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationArn);
        hash.AddValue(ApplicationVersionId);
        hash.AddValue(InputDescriptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
