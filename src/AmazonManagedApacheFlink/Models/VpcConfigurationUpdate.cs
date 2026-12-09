using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record VpcConfigurationUpdate
{
    /// <summary>
    /// Describes an update to the ID of the VPC configuration.
    /// </summary>
    [JsonPropertyName("VpcConfigurationId")]
    public required string VpcConfigurationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Describes updates to the array of Subnet IDs used by the VPC configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetIdUpdates")]
    public IReadOnlyList<string>? SubnetIdUpdates { get; init; }

    /// <summary>
    /// Describes updates to the array of SecurityGroup IDs used by the VPC configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIdUpdates")]
    public IReadOnlyList<string>? SecurityGroupIdUpdates { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VpcConfigurationUpdate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcConfigurationId.ValueEquals(other.VpcConfigurationId)
            && SubnetIdUpdates.ValueEquals(other.SubnetIdUpdates)
            && SecurityGroupIdUpdates.ValueEquals(other.SecurityGroupIdUpdates)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpcConfigurationId);
        hash.AddValue(SubnetIdUpdates);
        hash.AddValue(SecurityGroupIdUpdates);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
