using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Specifies the type of key used for encryption at rest.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KeyType>))]
public sealed class KeyType : OpenStringEnum<KeyType>
{
    private KeyType(string value) : base(value)
    {
    }

    public static readonly KeyType AwsOwnedKey = new("AWS_OWNED_KEY");

    public static readonly KeyType CustomerManagedKey = new("CUSTOMER_MANAGED_KEY");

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
