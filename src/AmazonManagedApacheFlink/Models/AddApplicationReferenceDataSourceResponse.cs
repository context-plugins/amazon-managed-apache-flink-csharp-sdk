using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record AddApplicationReferenceDataSourceResponse
{
    /// <summary>
    /// The application Amazon Resource Name (ARN).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationARN")]
    public string? ApplicationArn { get; init; }

    /// <summary>
    /// The updated application version ID. Kinesis Data Analytics increments this ID when the application is updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationVersionId")]
    public int? ApplicationVersionId { get; init; }

    /// <summary>
    /// Describes reference data sources configured for the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReferenceDataSourceDescriptions")]
    public IReadOnlyList<ReferenceDataSourceDescription>? ReferenceDataSourceDescriptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddApplicationReferenceDataSourceResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationArn.ValueEquals(other.ApplicationArn)
            && ApplicationVersionId.ValueEquals(other.ApplicationVersionId)
            && ReferenceDataSourceDescriptions.ValueEquals(other.ReferenceDataSourceDescriptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationArn);
        hash.AddValue(ApplicationVersionId);
        hash.AddValue(ReferenceDataSourceDescriptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
