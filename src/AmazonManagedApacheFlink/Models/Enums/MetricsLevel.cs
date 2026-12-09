using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Describes the granularity of the CloudWatch Logs for an application. The Parallelism level is not recommended for applications with a Parallelism over 64 due to excessive costs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MetricsLevel>))]
public sealed class MetricsLevel : OpenStringEnum<MetricsLevel>
{
    private MetricsLevel(string value) : base(value)
    {
    }

    public static readonly MetricsLevel Application = new("APPLICATION");

    public static readonly MetricsLevel Task = new("TASK");

    public static readonly MetricsLevel Operator = new("OPERATOR");

    public static readonly MetricsLevel Parallelism = new("PARALLELISM");

    public TResult Match<TResult>(Func<TResult> onApplication,
        Func<TResult> onTask,
        Func<TResult> onOperator,
        Func<TResult> onParallelism,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Application => onApplication(),
            _ when this == Task => onTask(),
            _ when this == Operator => onOperator(),
            _ when this == Parallelism => onParallelism(),
            _ => otherwise(Value)
        };

    public void Match(Action onApplication,
        Action onTask,
        Action onOperator,
        Action onParallelism,
        Action<string> otherwise)
    {
        if (this == Application) onApplication();
        else if (this == Task) onTask();
        else if (this == Operator) onOperator();
        else if (this == Parallelism) onParallelism();
        else otherwise(Value);
    }
}
