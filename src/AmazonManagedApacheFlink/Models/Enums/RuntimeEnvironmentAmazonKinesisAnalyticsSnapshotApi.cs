using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// The Flink runtime of the application that the snapshot was created from. This field is not present for imported snapshots.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RuntimeEnvironmentAmazonKinesisAnalyticsSnapshotApi>))]
public sealed class RuntimeEnvironmentAmazonKinesisAnalyticsSnapshotApi : OpenStringEnum<RuntimeEnvironmentAmazonKinesisAnalyticsSnapshotApi>
{
    private RuntimeEnvironmentAmazonKinesisAnalyticsSnapshotApi(string value) : base(value)
    {
    }

    public static readonly RuntimeEnvironmentAmazonKinesisAnalyticsSnapshotApi Sql10 = new("SQL-1_0");

    public static readonly RuntimeEnvironmentAmazonKinesisAnalyticsSnapshotApi Flink16 = new("FLINK-1_6");

    public static readonly RuntimeEnvironmentAmazonKinesisAnalyticsSnapshotApi Flink18 = new("FLINK-1_8");

    public static readonly RuntimeEnvironmentAmazonKinesisAnalyticsSnapshotApi ZeppelinFlink10 = new(
        "ZEPPELIN-FLINK-1_0");

    public static readonly RuntimeEnvironmentAmazonKinesisAnalyticsSnapshotApi Flink111 = new("FLINK-1_11");

    public static readonly RuntimeEnvironmentAmazonKinesisAnalyticsSnapshotApi Flink113 = new("FLINK-1_13");

    public static readonly RuntimeEnvironmentAmazonKinesisAnalyticsSnapshotApi ZeppelinFlink20 = new(
        "ZEPPELIN-FLINK-2_0");

    public static readonly RuntimeEnvironmentAmazonKinesisAnalyticsSnapshotApi Flink115 = new("FLINK-1_15");

    public static readonly RuntimeEnvironmentAmazonKinesisAnalyticsSnapshotApi ZeppelinFlink30 = new(
        "ZEPPELIN-FLINK-3_0");

    public static readonly RuntimeEnvironmentAmazonKinesisAnalyticsSnapshotApi Flink118 = new("FLINK-1_18");

    public static readonly RuntimeEnvironmentAmazonKinesisAnalyticsSnapshotApi Flink119 = new("FLINK-1_19");

    public static readonly RuntimeEnvironmentAmazonKinesisAnalyticsSnapshotApi Flink120 = new("FLINK-1_20");

    public static readonly RuntimeEnvironmentAmazonKinesisAnalyticsSnapshotApi Flink22 = new("FLINK-2_2");

    public static readonly RuntimeEnvironmentAmazonKinesisAnalyticsSnapshotApi Flink23 = new("FLINK-2_3");

    public TResult Match<TResult>(Func<TResult> onSql10,
        Func<TResult> onFlink16,
        Func<TResult> onFlink18,
        Func<TResult> onZeppelinFlink10,
        Func<TResult> onFlink111,
        Func<TResult> onFlink113,
        Func<TResult> onZeppelinFlink20,
        Func<TResult> onFlink115,
        Func<TResult> onZeppelinFlink30,
        Func<TResult> onFlink118,
        Func<TResult> onFlink119,
        Func<TResult> onFlink120,
        Func<TResult> onFlink22,
        Func<TResult> onFlink23,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sql10 => onSql10(),
            _ when this == Flink16 => onFlink16(),
            _ when this == Flink18 => onFlink18(),
            _ when this == ZeppelinFlink10 => onZeppelinFlink10(),
            _ when this == Flink111 => onFlink111(),
            _ when this == Flink113 => onFlink113(),
            _ when this == ZeppelinFlink20 => onZeppelinFlink20(),
            _ when this == Flink115 => onFlink115(),
            _ when this == ZeppelinFlink30 => onZeppelinFlink30(),
            _ when this == Flink118 => onFlink118(),
            _ when this == Flink119 => onFlink119(),
            _ when this == Flink120 => onFlink120(),
            _ when this == Flink22 => onFlink22(),
            _ when this == Flink23 => onFlink23(),
            _ => otherwise(Value)
        };

    public void Match(Action onSql10,
        Action onFlink16,
        Action onFlink18,
        Action onZeppelinFlink10,
        Action onFlink111,
        Action onFlink113,
        Action onZeppelinFlink20,
        Action onFlink115,
        Action onZeppelinFlink30,
        Action onFlink118,
        Action onFlink119,
        Action onFlink120,
        Action onFlink22,
        Action onFlink23,
        Action<string> otherwise)
    {
        if (this == Sql10) onSql10();
        else if (this == Flink16) onFlink16();
        else if (this == Flink18) onFlink18();
        else if (this == ZeppelinFlink10) onZeppelinFlink10();
        else if (this == Flink111) onFlink111();
        else if (this == Flink113) onFlink113();
        else if (this == ZeppelinFlink20) onZeppelinFlink20();
        else if (this == Flink115) onFlink115();
        else if (this == ZeppelinFlink30) onZeppelinFlink30();
        else if (this == Flink118) onFlink118();
        else if (this == Flink119) onFlink119();
        else if (this == Flink120) onFlink120();
        else if (this == Flink22) onFlink22();
        else if (this == Flink23) onFlink23();
        else otherwise(Value);
    }
}
