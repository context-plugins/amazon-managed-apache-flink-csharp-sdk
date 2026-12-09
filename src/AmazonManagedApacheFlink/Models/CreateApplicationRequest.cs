using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;
using AmazonManagedApacheFlink.Models.Enums;

namespace AmazonManagedApacheFlink.Models;

public record CreateApplicationRequest
{
    /// <summary>
    /// The name of your application (for example, sample-app).
    /// </summary>
    [JsonPropertyName("ApplicationName")]
    public required string ApplicationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A summary description of the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationDescription")]
    public string? ApplicationDescription { get; init; }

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
    /// The IAM role used by the application to access Kinesis data streams, Kinesis Data Firehose delivery streams, Amazon S3 objects, and other external resources.
    /// </summary>
    [JsonPropertyName("ServiceExecutionRole")]
    public required string ServiceExecutionRole
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationConfiguration")]
    public ApplicationConfiguration? ApplicationConfiguration { get; init; }

    /// <summary>
    /// Use this parameter to configure an Amazon CloudWatch log stream to monitor application configuration errors.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchLoggingOptions")]
    public IReadOnlyList<CloudWatchLoggingOption>? CloudWatchLoggingOptions { get; init; }

    /// <summary>
    /// A list of one or more tags to assign to the application. A tag is a key-value pair that identifies an application. Note that the maximum number of application tags includes system tags. The maximum number of user-defined application tags is 50. For more information, see Using Tagging.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Use the STREAMING mode to create a Managed Service for Apache Flink application. To create a Managed Service for Apache Flink Studio notebook, use the INTERACTIVE mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationMode")]
    public ApplicationModeCreateApplicationRequest? ApplicationMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateApplicationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationName.ValueEquals(other.ApplicationName)
            && ApplicationDescription.ValueEquals(other.ApplicationDescription)
            && RuntimeEnvironment.ValueEquals(other.RuntimeEnvironment)
            && ServiceExecutionRole.ValueEquals(other.ServiceExecutionRole)
            && ApplicationConfiguration.ValueEquals(other.ApplicationConfiguration)
            && CloudWatchLoggingOptions.ValueEquals(other.CloudWatchLoggingOptions)
            && Tags.ValueEquals(other.Tags)
            && ApplicationMode.ValueEquals(other.ApplicationMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationName);
        hash.AddValue(ApplicationDescription);
        hash.AddValue(RuntimeEnvironment);
        hash.AddValue(ServiceExecutionRole);
        hash.AddValue(ApplicationConfiguration);
        hash.AddValue(CloudWatchLoggingOptions);
        hash.AddValue(Tags);
        hash.AddValue(ApplicationMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
