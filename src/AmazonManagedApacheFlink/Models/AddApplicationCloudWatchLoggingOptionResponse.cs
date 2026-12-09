using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Extensions;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record AddApplicationCloudWatchLoggingOptionResponse
{
    /// <summary>
    /// The application's ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationARN")]
    public string? ApplicationArn { get; init; }

    /// <summary>
    /// The new version ID of the SQL-based Kinesis Data Analytics application. Kinesis Data Analytics updates the ApplicationVersionId each time you change the CloudWatch logging options.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationVersionId")]
    public int? ApplicationVersionId { get; init; }

    /// <summary>
    /// The descriptions of the current CloudWatch logging options for the SQL-based Kinesis Data Analytics application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchLoggingOptionDescriptions")]
    public IReadOnlyList<CloudWatchLoggingOptionDescription>? CloudWatchLoggingOptionDescriptions { get; init; }

    /// <summary>
    /// The operation ID that can be used to track the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationId")]
    public string? OperationId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddApplicationCloudWatchLoggingOptionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationArn.ValueEquals(other.ApplicationArn)
            && ApplicationVersionId.ValueEquals(other.ApplicationVersionId)
            && CloudWatchLoggingOptionDescriptions.ValueEquals(other.CloudWatchLoggingOptionDescriptions)
            && OperationId.ValueEquals(other.OperationId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationArn);
        hash.AddValue(ApplicationVersionId);
        hash.AddValue(CloudWatchLoggingOptionDescriptions);
        hash.AddValue(OperationId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
