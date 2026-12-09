using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// The status of the application.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApplicationStatus>))]
public sealed class ApplicationStatus : OpenStringEnum<ApplicationStatus>
{
    private ApplicationStatus(string value) : base(value)
    {
    }

    public static readonly ApplicationStatus Deleting = new("DELETING");

    public static readonly ApplicationStatus Starting = new("STARTING");

    public static readonly ApplicationStatus Stopping = new("STOPPING");

    public static readonly ApplicationStatus Ready = new("READY");

    public static readonly ApplicationStatus Running = new("RUNNING");

    public static readonly ApplicationStatus Updating = new("UPDATING");

    public static readonly ApplicationStatus Autoscaling = new("AUTOSCALING");

    public static readonly ApplicationStatus ForceStopping = new("FORCE_STOPPING");

    public static readonly ApplicationStatus RollingBack = new("ROLLING_BACK");

    public static readonly ApplicationStatus Maintenance = new("MAINTENANCE");

    public static readonly ApplicationStatus RolledBack = new("ROLLED_BACK");

    public TResult Match<TResult>(Func<TResult> onDeleting,
        Func<TResult> onStarting,
        Func<TResult> onStopping,
        Func<TResult> onReady,
        Func<TResult> onRunning,
        Func<TResult> onUpdating,
        Func<TResult> onAutoscaling,
        Func<TResult> onForceStopping,
        Func<TResult> onRollingBack,
        Func<TResult> onMaintenance,
        Func<TResult> onRolledBack,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Deleting => onDeleting(),
            _ when this == Starting => onStarting(),
            _ when this == Stopping => onStopping(),
            _ when this == Ready => onReady(),
            _ when this == Running => onRunning(),
            _ when this == Updating => onUpdating(),
            _ when this == Autoscaling => onAutoscaling(),
            _ when this == ForceStopping => onForceStopping(),
            _ when this == RollingBack => onRollingBack(),
            _ when this == Maintenance => onMaintenance(),
            _ when this == RolledBack => onRolledBack(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeleting,
        Action onStarting,
        Action onStopping,
        Action onReady,
        Action onRunning,
        Action onUpdating,
        Action onAutoscaling,
        Action onForceStopping,
        Action onRollingBack,
        Action onMaintenance,
        Action onRolledBack,
        Action<string> otherwise)
    {
        if (this == Deleting) onDeleting();
        else if (this == Starting) onStarting();
        else if (this == Stopping) onStopping();
        else if (this == Ready) onReady();
        else if (this == Running) onRunning();
        else if (this == Updating) onUpdating();
        else if (this == Autoscaling) onAutoscaling();
        else if (this == ForceStopping) onForceStopping();
        else if (this == RollingBack) onRollingBack();
        else if (this == Maintenance) onMaintenance();
        else if (this == RolledBack) onRolledBack();
        else otherwise(Value);
    }
}
