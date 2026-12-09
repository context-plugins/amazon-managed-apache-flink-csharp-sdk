using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Specifies the type of key to be used for encryption at rest.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KeyTypeUpdate>))]
public sealed class KeyTypeUpdate : OpenStringEnum<KeyTypeUpdate>
{
    private KeyTypeUpdate(string value) : base(value)
    {
    }

    public static readonly KeyTypeUpdate AwsOwnedKey = new("AWS_OWNED_KEY");

    public static readonly KeyTypeUpdate CustomerManagedKey = new("CUSTOMER_MANAGED_KEY");

    public TResult Match<TResult>(Func<TResult> onAwsOwnedKey,
        Func<TResult> onCustomerManagedKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOwnedKey => onAwsOwnedKey(),
            _ when this == CustomerManagedKey => onCustomerManagedKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOwnedKey, Action onCustomerManagedKey, Action<string> otherwise)
    {
        if (this == AwsOwnedKey) onAwsOwnedKey();
        else if (this == CustomerManagedKey) onCustomerManagedKey();
        else otherwise(Value);
    }
}
