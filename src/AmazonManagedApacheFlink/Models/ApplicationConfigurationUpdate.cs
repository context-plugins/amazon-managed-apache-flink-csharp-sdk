using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record ApplicationConfigurationUpdate
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SqlApplicationConfigurationUpdate")]
    public SqlApplicationConfigurationUpdate? SqlApplicationConfigurationUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationCodeConfigurationUpdate")]
    public ApplicationCodeConfigurationUpdate? ApplicationCodeConfigurationUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlinkApplicationConfigurationUpdate")]
    public FlinkApplicationConfigurationUpdate? FlinkApplicationConfigurationUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnvironmentPropertyUpdates")]
    public EnvironmentPropertyUpdates? EnvironmentPropertyUpdates { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationSnapshotConfigurationUpdate")]
    public ApplicationSnapshotConfigurationUpdate? ApplicationSnapshotConfigurationUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationSystemRollbackConfigurationUpdate")]
    public ApplicationSystemRollbackConfigurationUpdate? ApplicationSystemRollbackConfigurationUpdate { get; init; }

    /// <summary>
    /// Updates to the array of descriptions of VPC configurations available to the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConfigurationUpdates")]
    public IReadOnlyList<VpcConfigurationUpdate>? VpcConfigurationUpdates { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZeppelinApplicationConfigurationUpdate")]
    public ZeppelinApplicationConfigurationUpdate? ZeppelinApplicationConfigurationUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationEncryptionConfigurationUpdate")]
    public ApplicationEncryptionConfigurationUpdate? ApplicationEncryptionConfigurationUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApplicationConfigurationUpdate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SqlApplicationConfigurationUpdate.ValueEquals(other.SqlApplicationConfigurationUpdate)
            && ApplicationCodeConfigurationUpdate.ValueEquals(other.ApplicationCodeConfigurationUpdate)
            && FlinkApplicationConfigurationUpdate.ValueEquals(other.FlinkApplicationConfigurationUpdate)
            && EnvironmentPropertyUpdates.ValueEquals(other.EnvironmentPropertyUpdates)
            && ApplicationSnapshotConfigurationUpdate.ValueEquals(other.ApplicationSnapshotConfigurationUpdate)
            && ApplicationSystemRollbackConfigurationUpdate.ValueEquals(
                other.ApplicationSystemRollbackConfigurationUpdate)
            && VpcConfigurationUpdates.ValueEquals(other.VpcConfigurationUpdates)
            && ZeppelinApplicationConfigurationUpdate.ValueEquals(other.ZeppelinApplicationConfigurationUpdate)
            && ApplicationEncryptionConfigurationUpdate.ValueEquals(other.ApplicationEncryptionConfigurationUpdate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SqlApplicationConfigurationUpdate);
        hash.AddValue(ApplicationCodeConfigurationUpdate);
        hash.AddValue(FlinkApplicationConfigurationUpdate);
        hash.AddValue(EnvironmentPropertyUpdates);
        hash.AddValue(ApplicationSnapshotConfigurationUpdate);
        hash.AddValue(ApplicationSystemRollbackConfigurationUpdate);
        hash.AddValue(VpcConfigurationUpdates);
        hash.AddValue(ZeppelinApplicationConfigurationUpdate);
        hash.AddValue(ApplicationEncryptionConfigurationUpdate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
