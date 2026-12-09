using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record AddApplicationVpcConfigurationResponse
{
    /// <summary>
    /// The ARN of the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationARN")]
    public string? ApplicationArn { get; init; }

    /// <summary>
    /// Provides the current application version. Managed Service for Apache Flink updates the ApplicationVersionId each time you update the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationVersionId")]
    public int? ApplicationVersionId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConfigurationDescription")]
    public VpcConfigurationDescription? VpcConfigurationDescription { get; init; }

    /// <summary>
    /// The operation ID that can be used to track the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationId")]
    public string? OperationId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
