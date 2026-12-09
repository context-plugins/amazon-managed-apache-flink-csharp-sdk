using System;
using System.Text.Json.Serialization;
using AmazonManagedApacheFlink.Core.Enum;

namespace AmazonManagedApacheFlink.Models.Enums;

/// <summary>
/// Specifies the type of key used for encryption.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KeyTypeEncryptionConfigurationDescription>))]
public sealed class KeyTypeEncryptionConfigurationDescription : OpenStringEnum<KeyTypeEncryptionConfigurationDescription>
{
    private KeyTypeEncryptionConfigurationDescription(string value) : base(value)
    {
    }

    public static readonly KeyTypeEncryptionConfigurationDescription AwsOwnedKey = new("AWS_OWNED_KEY");

    public static readonly KeyTypeEncryptionConfigurationDescription CustomerManagedKey = new("CUSTOMER_MANAGED_KEY");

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
