using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record ApplicationConfigurationDescription
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SqlApplicationConfigurationDescription")]
    public SqlApplicationConfigurationDescription? SqlApplicationConfigurationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationCodeConfigurationDescription")]
    public ApplicationCodeConfigurationDescription? ApplicationCodeConfigurationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RunConfigurationDescription")]
    public RunConfigurationDescription? RunConfigurationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlinkApplicationConfigurationDescription")]
    public FlinkApplicationConfigurationDescription? FlinkApplicationConfigurationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnvironmentPropertyDescriptions")]
    public EnvironmentPropertyDescriptions? EnvironmentPropertyDescriptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationSnapshotConfigurationDescription")]
    public ApplicationSnapshotConfigurationDescription? ApplicationSnapshotConfigurationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationSystemRollbackConfigurationDescription")]
    public ApplicationSystemRollbackConfigurationDescription? ApplicationSystemRollbackConfigurationDescription { get; init; }

    /// <summary>
    /// The array of descriptions of VPC configurations available to the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConfigurationDescriptions")]
    public IReadOnlyList<VpcConfigurationDescription>? VpcConfigurationDescriptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZeppelinApplicationConfigurationDescription")]
    public ZeppelinApplicationConfigurationDescription? ZeppelinApplicationConfigurationDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationEncryptionConfigurationDescription")]
    public ApplicationEncryptionConfigurationDescription? ApplicationEncryptionConfigurationDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApplicationConfigurationDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SqlApplicationConfigurationDescription.ValueEquals(other.SqlApplicationConfigurationDescription)
            && ApplicationCodeConfigurationDescription.ValueEquals(other.ApplicationCodeConfigurationDescription)
            && RunConfigurationDescription.ValueEquals(other.RunConfigurationDescription)
            && FlinkApplicationConfigurationDescription.ValueEquals(other.FlinkApplicationConfigurationDescription)
            && EnvironmentPropertyDescriptions.ValueEquals(other.EnvironmentPropertyDescriptions)
            && ApplicationSnapshotConfigurationDescription.ValueEquals(
                other.ApplicationSnapshotConfigurationDescription)
            && ApplicationSystemRollbackConfigurationDescription.ValueEquals(
                other.ApplicationSystemRollbackConfigurationDescription)
            && VpcConfigurationDescriptions.ValueEquals(other.VpcConfigurationDescriptions)
            && ZeppelinApplicationConfigurationDescription.ValueEquals(
                other.ZeppelinApplicationConfigurationDescription)
            && ApplicationEncryptionConfigurationDescription.ValueEquals(
                other.ApplicationEncryptionConfigurationDescription)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SqlApplicationConfigurationDescription);
        hash.AddValue(ApplicationCodeConfigurationDescription);
        hash.AddValue(RunConfigurationDescription);
        hash.AddValue(FlinkApplicationConfigurationDescription);
        hash.AddValue(EnvironmentPropertyDescriptions);
        hash.AddValue(ApplicationSnapshotConfigurationDescription);
        hash.AddValue(ApplicationSystemRollbackConfigurationDescription);
        hash.AddValue(VpcConfigurationDescriptions);
        hash.AddValue(ZeppelinApplicationConfigurationDescription);
        hash.AddValue(ApplicationEncryptionConfigurationDescription);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
