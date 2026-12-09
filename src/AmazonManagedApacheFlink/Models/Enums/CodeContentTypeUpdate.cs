using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Describes updates to the code content type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeContentTypeUpdate>))]
public sealed class CodeContentTypeUpdate : OpenStringEnum<CodeContentTypeUpdate>
{
    private CodeContentTypeUpdate(string value) : base(value)
    {
    }

    public static readonly CodeContentTypeUpdate Plaintext = new("PLAINTEXT");

    public static readonly CodeContentTypeUpdate Zipfile = new("ZIPFILE");

    public TResult Match<TResult>(Func<TResult> onPlaintext,
        Func<TResult> onZipfile,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Plaintext => onPlaintext(),
            _ when this == Zipfile => onZipfile(),
            _ => otherwise(Value)
        };

    public void Match(Action onPlaintext, Action onZipfile, Action<string> otherwise)
    {
        if (this == Plaintext) onPlaintext();
        else if (this == Zipfile) onZipfile();
        else otherwise(Value);
    }
}
