using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// UDF stands for user-defined functions. This type of artifact must be in an S3 bucket. A DEPENDENCY_JAR can be in either Maven or an S3 bucket.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ArtifactType>))]
public sealed class ArtifactType : OpenStringEnum<ArtifactType>
{
    private ArtifactType(string value) : base(value)
    {
    }

    public static readonly ArtifactType Udf = new("UDF");

    public static readonly ArtifactType DependencyJar = new("DEPENDENCY_JAR");

    public TResult Match<TResult>(Func<TResult> onUdf,
        Func<TResult> onDependencyJar,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Udf => onUdf(),
            _ when this == DependencyJar => onDependencyJar(),
            _ => otherwise(Value)
        };

    public void Match(Action onUdf, Action onDependencyJar, Action<string> otherwise)
    {
        if (this == Udf) onUdf();
        else if (this == DependencyJar) onDependencyJar();
        else otherwise(Value);
    }
}
