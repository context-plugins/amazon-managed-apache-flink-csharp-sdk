using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record RunConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlinkRunConfiguration")]
    public FlinkRunConfiguration? FlinkRunConfiguration { get; init; }

    /// <summary>
    /// Describes the starting parameters for a SQL-based Kinesis Data Analytics application application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SqlRunConfigurations")]
    public IReadOnlyList<SqlRunConfiguration>? SqlRunConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationRestoreConfiguration")]
    public ApplicationRestoreConfiguration? ApplicationRestoreConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RunConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FlinkRunConfiguration.ValueEquals(other.FlinkRunConfiguration)
            && SqlRunConfigurations.ValueEquals(other.SqlRunConfigurations)
            && ApplicationRestoreConfiguration.ValueEquals(other.ApplicationRestoreConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FlinkRunConfiguration);
        hash.AddValue(SqlRunConfigurations);
        hash.AddValue(ApplicationRestoreConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
