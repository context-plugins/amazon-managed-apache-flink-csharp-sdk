using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// The format of the snapshot being imported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SnapshotFormat>))]
public sealed class SnapshotFormat : OpenStringEnum<SnapshotFormat>
{
    private SnapshotFormat(string value) : base(value)
    {
    }

    public static readonly SnapshotFormat Canonical = new("CANONICAL");

    public TResult Match<TResult>(Func<TResult> onCanonical, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Canonical => onCanonical(),
            _ => otherwise(Value)
        };

    public void Match(Action onCanonical, Action<string> otherwise)
    {
        if (this == Canonical) onCanonical();
        else otherwise(Value);
    }
}
