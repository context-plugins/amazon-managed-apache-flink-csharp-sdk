using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record ApplicationDetail
{
    /// <summary>
    /// The ARN of the application.
    /// </summary>
    [JsonPropertyName("ApplicationARN")]
    public required string ApplicationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationDescription")]
    public string? ApplicationDescription { get; init; }

    /// <summary>
    /// The name of the application.
    /// </summary>
    [JsonPropertyName("ApplicationName")]
    public required string ApplicationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The runtime environment for the application.
    /// </summary>
    [JsonPropertyName("RuntimeEnvironment")]
    public required RuntimeEnvironmentEnum RuntimeEnvironment
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the IAM role that the application uses to access external resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceExecutionRole")]
    public string? ServiceExecutionRole { get; init; }

    /// <summary>
    /// The status of the application.
    /// </summary>
    [JsonPropertyName("ApplicationStatus")]
    public required ApplicationStatus ApplicationStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Provides the current application version. Managed Service for Apache Flink updates the ApplicationVersionId each time you update the application.
    /// </summary>
    [JsonPropertyName("ApplicationVersionId")]
    public required int ApplicationVersionId { get; init; }

    /// <summary>
    /// The current timestamp when the application was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTimestamp")]
    public DateTimeOffset? CreateTimestamp { get; init; }

    /// <summary>
    /// The current timestamp when the application was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdateTimestamp")]
    public DateTimeOffset? LastUpdateTimestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationConfigurationDescription")]
    public ApplicationConfigurationDescription? ApplicationConfigurationDescription { get; init; }

    /// <summary>
    /// Describes the application Amazon CloudWatch logging options.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchLoggingOptionDescriptions")]
    public IReadOnlyList<CloudWatchLoggingOptionDescription>? CloudWatchLoggingOptionDescriptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationMaintenanceConfigurationDescription")]
    public ApplicationMaintenanceConfigurationDescription? ApplicationMaintenanceConfigurationDescription { get; init; }

    /// <summary>
    /// The previous application version before the latest application update. RollbackApplication reverts the application to this version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationVersionUpdatedFrom")]
    public int? ApplicationVersionUpdatedFrom { get; init; }

    /// <summary>
    /// If you reverted the application using RollbackApplication, the application version when RollbackApplication was called.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationVersionRolledBackFrom")]
    public int? ApplicationVersionRolledBackFrom { get; init; }

    /// <summary>
    /// The timestamp that indicates when the application version was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationVersionCreateTimestamp")]
    public DateTimeOffset? ApplicationVersionCreateTimestamp { get; init; }

    /// <summary>
    /// A value you use to implement strong concurrency for application updates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConditionalToken")]
    public string? ConditionalToken { get; init; }

    /// <summary>
    /// The version to which you want to roll back the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationVersionRolledBackTo")]
    public int? ApplicationVersionRolledBackTo { get; init; }

    /// <summary>
    /// To create a Managed Service for Apache Flink Studio notebook, you must set the mode to INTERACTIVE. However, for a Managed Service for Apache Flink application, the mode is optional.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationMode")]
    public ApplicationMode? ApplicationMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApplicationDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationArn.ValueEquals(other.ApplicationArn)
            && ApplicationDescription.ValueEquals(other.ApplicationDescription)
            && ApplicationName.ValueEquals(other.ApplicationName)
            && RuntimeEnvironment.ValueEquals(other.RuntimeEnvironment)
            && ServiceExecutionRole.ValueEquals(other.ServiceExecutionRole)
            && ApplicationStatus.ValueEquals(other.ApplicationStatus)
            && ApplicationVersionId.ValueEquals(other.ApplicationVersionId)
            && CreateTimestamp.ValueEquals(other.CreateTimestamp)
            && LastUpdateTimestamp.ValueEquals(other.LastUpdateTimestamp)
            && ApplicationConfigurationDescription.ValueEquals(other.ApplicationConfigurationDescription)
            && CloudWatchLoggingOptionDescriptions.ValueEquals(other.CloudWatchLoggingOptionDescriptions)
            && ApplicationMaintenanceConfigurationDescription.ValueEquals(
                other.ApplicationMaintenanceConfigurationDescription)
            && ApplicationVersionUpdatedFrom.ValueEquals(other.ApplicationVersionUpdatedFrom)
            && ApplicationVersionRolledBackFrom.ValueEquals(other.ApplicationVersionRolledBackFrom)
            && ApplicationVersionCreateTimestamp.ValueEquals(other.ApplicationVersionCreateTimestamp)
            && ConditionalToken.ValueEquals(other.ConditionalToken)
            && ApplicationVersionRolledBackTo.ValueEquals(other.ApplicationVersionRolledBackTo)
            && ApplicationMode.ValueEquals(other.ApplicationMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationArn);
        hash.AddValue(ApplicationDescription);
        hash.AddValue(ApplicationName);
        hash.AddValue(RuntimeEnvironment);
        hash.AddValue(ServiceExecutionRole);
        hash.AddValue(ApplicationStatus);
        hash.AddValue(ApplicationVersionId);
        hash.AddValue(CreateTimestamp);
        hash.AddValue(LastUpdateTimestamp);
        hash.AddValue(ApplicationConfigurationDescription);
        hash.AddValue(CloudWatchLoggingOptionDescriptions);
        hash.AddValue(ApplicationMaintenanceConfigurationDescription);
        hash.AddValue(ApplicationVersionUpdatedFrom);
        hash.AddValue(ApplicationVersionRolledBackFrom);
        hash.AddValue(ApplicationVersionCreateTimestamp);
        hash.AddValue(ConditionalToken);
        hash.AddValue(ApplicationVersionRolledBackTo);
        hash.AddValue(ApplicationMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
