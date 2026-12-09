using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record ZeppelinApplicationConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MonitoringConfiguration")]
    public ZeppelinMonitoringConfiguration? MonitoringConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CatalogConfiguration")]
    public CatalogConfiguration? CatalogConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeployAsApplicationConfiguration")]
    public DeployAsApplicationConfiguration? DeployAsApplicationConfiguration { get; init; }

    /// <summary>
    /// Custom artifacts are dependency JARs and user-defined functions (UDF).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomArtifactsConfiguration")]
    public IReadOnlyList<CustomArtifactConfiguration>? CustomArtifactsConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ZeppelinApplicationConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MonitoringConfiguration.ValueEquals(other.MonitoringConfiguration)
            && CatalogConfiguration.ValueEquals(other.CatalogConfiguration)
            && DeployAsApplicationConfiguration.ValueEquals(other.DeployAsApplicationConfiguration)
            && CustomArtifactsConfiguration.ValueEquals(other.CustomArtifactsConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MonitoringConfiguration);
        hash.AddValue(CatalogConfiguration);
        hash.AddValue(DeployAsApplicationConfiguration);
        hash.AddValue(CustomArtifactsConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
