using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Specifies the format of the records on the output stream.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RecordFormatTypeDestinationSchema>))]
public sealed class RecordFormatTypeDestinationSchema : OpenStringEnum<RecordFormatTypeDestinationSchema>
{
    private RecordFormatTypeDestinationSchema(string value) : base(value)
    {
    }

    public static readonly RecordFormatTypeDestinationSchema Json = new("JSON");

    public static readonly RecordFormatTypeDestinationSchema Csv = new("CSV");

    public TResult Match<TResult>(Func<TResult> onJson, Func<TResult> onCsv, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Json => onJson(),
            _ when this == Csv => onCsv(),
            _ => otherwise(Value)
        };

    public void Match(Action onJson, Action onCsv, Action<string> otherwise)
    {
        if (this == Json) onJson();
        else if (this == Csv) onCsv();
        else otherwise(Value);
    }
}
