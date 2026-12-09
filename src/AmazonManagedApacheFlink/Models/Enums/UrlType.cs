using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// The type of the extension for which to create and return a URL. Currently, the only valid extension URL type is FLINK_DASHBOARD_URL.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UrlType>))]
public sealed class UrlType : OpenStringEnum<UrlType>
{
    private UrlType(string value) : base(value)
    {
    }

    public static readonly UrlType FlinkDashboardUrl = new("FLINK_DASHBOARD_URL");

    public static readonly UrlType ZeppelinUiUrl = new("ZEPPELIN_UI_URL");

    public TResult Match<TResult>(Func<TResult> onFlinkDashboardUrl,
        Func<TResult> onZeppelinUiUrl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FlinkDashboardUrl => onFlinkDashboardUrl(),
            _ when this == ZeppelinUiUrl => onZeppelinUiUrl(),
            _ => otherwise(Value)
        };

    public void Match(Action onFlinkDashboardUrl, Action onZeppelinUiUrl, Action<string> otherwise)
    {
        if (this == FlinkDashboardUrl) onFlinkDashboardUrl();
        else if (this == ZeppelinUiUrl) onZeppelinUiUrl();
        else otherwise(Value);
    }
}
