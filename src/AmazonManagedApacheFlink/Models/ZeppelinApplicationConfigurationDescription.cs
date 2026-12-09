using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record ZeppelinApplicationConfigurationDescription
{
    [JsonPropertyName("MonitoringConfigurationDescription")]
    public required ZeppelinMonitoringConfigurationDescription MonitoringConfigurationDescription
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CatalogConfigurationDescription")]
    public CatalogConfigurationDescription? CatalogConfigurationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeployAsApplicationConfigurationDescription")]
    public DeployAsApplicationConfigurationDescription? DeployAsApplicationConfigurationDescription { get; init; }

    /// <summary>
    /// Custom artifacts are dependency JARs and user-defined functions (UDF).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomArtifactsConfigurationDescription")]
    public IReadOnlyList<CustomArtifactConfigurationDescription>? CustomArtifactsConfigurationDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ZeppelinApplicationConfigurationDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MonitoringConfigurationDescription.ValueEquals(other.MonitoringConfigurationDescription)
            && CatalogConfigurationDescription.ValueEquals(other.CatalogConfigurationDescription)
            && DeployAsApplicationConfigurationDescription.ValueEquals(
                other.DeployAsApplicationConfigurationDescription)
            && CustomArtifactsConfigurationDescription.ValueEquals(other.CustomArtifactsConfigurationDescription)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MonitoringConfigurationDescription);
        hash.AddValue(CatalogConfigurationDescription);
        hash.AddValue(DeployAsApplicationConfigurationDescription);
        hash.AddValue(CustomArtifactsConfigurationDescription);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
