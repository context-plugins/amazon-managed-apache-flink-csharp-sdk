using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record ZeppelinApplicationConfigurationUpdate
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MonitoringConfigurationUpdate")]
    public ZeppelinMonitoringConfigurationUpdate? MonitoringConfigurationUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CatalogConfigurationUpdate")]
    public CatalogConfigurationUpdate? CatalogConfigurationUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeployAsApplicationConfigurationUpdate")]
    public DeployAsApplicationConfigurationUpdate? DeployAsApplicationConfigurationUpdate { get; init; }

    /// <summary>
    /// Updates to the customer artifacts. Custom artifacts are dependency JAR files and user-defined functions (UDF).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomArtifactsConfigurationUpdate")]
    public IReadOnlyList<CustomArtifactConfiguration>? CustomArtifactsConfigurationUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ZeppelinApplicationConfigurationUpdate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MonitoringConfigurationUpdate.ValueEquals(other.MonitoringConfigurationUpdate)
            && CatalogConfigurationUpdate.ValueEquals(other.CatalogConfigurationUpdate)
            && DeployAsApplicationConfigurationUpdate.ValueEquals(other.DeployAsApplicationConfigurationUpdate)
            && CustomArtifactsConfigurationUpdate.ValueEquals(other.CustomArtifactsConfigurationUpdate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MonitoringConfigurationUpdate);
        hash.AddValue(CatalogConfigurationUpdate);
        hash.AddValue(DeployAsApplicationConfigurationUpdate);
        hash.AddValue(CustomArtifactsConfigurationUpdate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
