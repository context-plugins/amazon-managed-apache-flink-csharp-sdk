using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Specifies whether the code content is in text or zip format.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeContentType>))]
public sealed class CodeContentType : OpenStringEnum<CodeContentType>
{
    private CodeContentType(string value) : base(value)
    {
    }

    public static readonly CodeContentType Plaintext = new("PLAINTEXT");

    public static readonly CodeContentType Zipfile = new("ZIPFILE");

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
