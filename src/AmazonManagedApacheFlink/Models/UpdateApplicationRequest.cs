using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record UpdateApplicationRequest
{
    /// <summary>
    /// The name of the application to update.
    /// </summary>
    [JsonPropertyName("ApplicationName")]
    public required string ApplicationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current application version ID. You must provide the CurrentApplicationVersionId or the ConditionalToken.You can retrieve the application version ID using DescribeApplication. For better concurrency support, use the ConditionalToken parameter instead of CurrentApplicationVersionId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentApplicationVersionId")]
    public int? CurrentApplicationVersionId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationConfigurationUpdate")]
    public ApplicationConfigurationUpdate? ApplicationConfigurationUpdate { get; init; }

    /// <summary>
    /// Describes updates to the service execution role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceExecutionRoleUpdate")]
    public string? ServiceExecutionRoleUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RunConfigurationUpdate")]
    public RunConfigurationUpdate? RunConfigurationUpdate { get; init; }

    /// <summary>
    /// Describes application Amazon CloudWatch logging option updates. You can only update existing CloudWatch logging options with this action. To add a new CloudWatch logging option, use AddApplicationCloudWatchLoggingOption.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchLoggingOptionUpdates")]
    public IReadOnlyList<CloudWatchLoggingOptionUpdate>? CloudWatchLoggingOptionUpdates { get; init; }

    /// <summary>
    /// A value you use to implement strong concurrency for application updates. You must provide the CurrentApplicationVersionId or the ConditionalToken. You get the application's current ConditionalToken using DescribeApplication. For better concurrency support, use the ConditionalToken parameter instead of CurrentApplicationVersionId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConditionalToken")]
    public string? ConditionalToken { get; init; }

    /// <summary>
    /// Updates the Managed Service for Apache Flink runtime environment used to run your code. To avoid issues you must: Ensure your new jar and dependencies are compatible with the new runtime selected. Ensure your new code's state is compatible with the snapshot from which your application will start
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuntimeEnvironmentUpdate")]
    public RuntimeEnvironmentUpdate? RuntimeEnvironmentUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateApplicationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationName.ValueEquals(other.ApplicationName)
            && CurrentApplicationVersionId.ValueEquals(other.CurrentApplicationVersionId)
            && ApplicationConfigurationUpdate.ValueEquals(other.ApplicationConfigurationUpdate)
            && ServiceExecutionRoleUpdate.ValueEquals(other.ServiceExecutionRoleUpdate)
            && RunConfigurationUpdate.ValueEquals(other.RunConfigurationUpdate)
            && CloudWatchLoggingOptionUpdates.ValueEquals(other.CloudWatchLoggingOptionUpdates)
            && ConditionalToken.ValueEquals(other.ConditionalToken)
            && RuntimeEnvironmentUpdate.ValueEquals(other.RuntimeEnvironmentUpdate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationName);
        hash.AddValue(CurrentApplicationVersionId);
        hash.AddValue(ApplicationConfigurationUpdate);
        hash.AddValue(ServiceExecutionRoleUpdate);
        hash.AddValue(RunConfigurationUpdate);
        hash.AddValue(CloudWatchLoggingOptionUpdates);
        hash.AddValue(ConditionalToken);
        hash.AddValue(RuntimeEnvironmentUpdate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
