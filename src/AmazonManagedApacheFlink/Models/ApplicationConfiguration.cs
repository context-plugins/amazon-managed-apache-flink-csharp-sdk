using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record ApplicationConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SqlApplicationConfiguration")]
    public SqlApplicationConfiguration? SqlApplicationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlinkApplicationConfiguration")]
    public FlinkApplicationConfiguration? FlinkApplicationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnvironmentProperties")]
    public EnvironmentProperties? EnvironmentProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationCodeConfiguration")]
    public ApplicationCodeConfiguration? ApplicationCodeConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationSnapshotConfiguration")]
    public ApplicationSnapshotConfiguration? ApplicationSnapshotConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationSystemRollbackConfiguration")]
    public ApplicationSystemRollbackConfiguration? ApplicationSystemRollbackConfiguration { get; init; }

    /// <summary>
    /// The array of descriptions of VPC configurations available to the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConfigurations")]
    public IReadOnlyList<VpcConfiguration>? VpcConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZeppelinApplicationConfiguration")]
    public ZeppelinApplicationConfiguration? ZeppelinApplicationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationEncryptionConfiguration")]
    public ApplicationEncryptionConfiguration? ApplicationEncryptionConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApplicationConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SqlApplicationConfiguration.ValueEquals(other.SqlApplicationConfiguration)
            && FlinkApplicationConfiguration.ValueEquals(other.FlinkApplicationConfiguration)
            && EnvironmentProperties.ValueEquals(other.EnvironmentProperties)
            && ApplicationCodeConfiguration.ValueEquals(other.ApplicationCodeConfiguration)
            && ApplicationSnapshotConfiguration.ValueEquals(other.ApplicationSnapshotConfiguration)
            && ApplicationSystemRollbackConfiguration.ValueEquals(other.ApplicationSystemRollbackConfiguration)
            && VpcConfigurations.ValueEquals(other.VpcConfigurations)
            && ZeppelinApplicationConfiguration.ValueEquals(other.ZeppelinApplicationConfiguration)
            && ApplicationEncryptionConfiguration.ValueEquals(other.ApplicationEncryptionConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SqlApplicationConfiguration);
        hash.AddValue(FlinkApplicationConfiguration);
        hash.AddValue(EnvironmentProperties);
        hash.AddValue(ApplicationCodeConfiguration);
        hash.AddValue(ApplicationSnapshotConfiguration);
        hash.AddValue(ApplicationSystemRollbackConfiguration);
        hash.AddValue(VpcConfigurations);
        hash.AddValue(ZeppelinApplicationConfiguration);
        hash.AddValue(ApplicationEncryptionConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
