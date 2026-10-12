using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The account type for ISV Account Type Migration. Set to 'ISV' or 'ISVSubAccount' to configure, empty string to clear, or omit to preserve the existing value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccountType>))]
public sealed record AccountType : OpenStringEnum<AccountType>
{
    private AccountType(string value) : base(value)
    {
    }

    public static readonly AccountType Isv = new("ISV");

    public static readonly AccountType IsvSubAccount = new("ISVSubAccount");

    public TResult Match<TResult>(Func<TResult> onIsv,
        Func<TResult> onIsvSubAccount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Isv => onIsv(),
            _ when this == IsvSubAccount => onIsvSubAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onIsv, Action onIsvSubAccount, Action<string> otherwise)
    {
        if (this == Isv) onIsv();
        else if (this == IsvSubAccount) onIsvSubAccount();
        else otherwise(Value);
    }
}
