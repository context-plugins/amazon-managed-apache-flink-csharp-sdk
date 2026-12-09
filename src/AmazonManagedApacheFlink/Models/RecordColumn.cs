using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Models;

namespace AmazonManagedApacheFlink.Models;

public record RecordColumn
{
    /// <summary>
    /// The name of the column that is created in the in-application input stream or reference table.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A reference to the data element in the streaming input or the reference data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Mapping")]
    public string? Mapping { get; init; }

    /// <summary>
    /// The type of column created in the in-application input stream or reference table.
    /// </summary>
    [JsonPropertyName("SqlType")]
    public required string SqlType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
