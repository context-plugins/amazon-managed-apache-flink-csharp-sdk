using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// The type of record format.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RecordFormatType>))]
public sealed class RecordFormatType : OpenStringEnum<RecordFormatType>
{
    private RecordFormatType(string value) : base(value)
    {
    }

    public static readonly RecordFormatType Json = new("JSON");

    public static readonly RecordFormatType Csv = new("CSV");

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
