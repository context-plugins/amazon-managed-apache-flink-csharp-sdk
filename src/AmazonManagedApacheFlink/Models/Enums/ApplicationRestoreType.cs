using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Specifies how the application should be restored.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApplicationRestoreType>))]
public sealed class ApplicationRestoreType : OpenStringEnum<ApplicationRestoreType>
{
    private ApplicationRestoreType(string value) : base(value)
    {
    }

    public static readonly ApplicationRestoreType SkipRestoreFromSnapshot = new("SKIP_RESTORE_FROM_SNAPSHOT");

    public static readonly ApplicationRestoreType RestoreFromLatestSnapshot = new("RESTORE_FROM_LATEST_SNAPSHOT");

    public static readonly ApplicationRestoreType RestoreFromCustomSnapshot = new("RESTORE_FROM_CUSTOM_SNAPSHOT");

    public TResult Match<TResult>(Func<TResult> onSkipRestoreFromSnapshot,
        Func<TResult> onRestoreFromLatestSnapshot,
        Func<TResult> onRestoreFromCustomSnapshot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SkipRestoreFromSnapshot => onSkipRestoreFromSnapshot(),
            _ when this == RestoreFromLatestSnapshot => onRestoreFromLatestSnapshot(),
            _ when this == RestoreFromCustomSnapshot => onRestoreFromCustomSnapshot(),
            _ => otherwise(Value)
        };

    public void Match(Action onSkipRestoreFromSnapshot,
        Action onRestoreFromLatestSnapshot,
        Action onRestoreFromCustomSnapshot,
        Action<string> otherwise)
    {
        if (this == SkipRestoreFromSnapshot) onSkipRestoreFromSnapshot();
        else if (this == RestoreFromLatestSnapshot) onRestoreFromLatestSnapshot();
        else if (this == RestoreFromCustomSnapshot) onRestoreFromCustomSnapshot();
        else otherwise(Value);
    }
}
