using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The type of this account. Either <c>Trial</c> or <c>Full</c> if it's been upgraded
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccountEnumType>))]
public sealed record AccountEnumType : OpenStringEnum<AccountEnumType>
{
    private AccountEnumType(string value) : base(value)
    {
    }

    public static readonly AccountEnumType Trial = new("Trial");

    public static readonly AccountEnumType Full = new("Full");

    public TResult Match<TResult>(Func<TResult> onTrial, Func<TResult> onFull, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Trial => onTrial(),
            _ when this == Full => onFull(),
            _ => otherwise(Value)
        };

    public void Match(Action onTrial, Action onFull, Action<string> otherwise)
    {
        if (this == Trial) onTrial();
        else if (this == Full) onFull();
        else otherwise(Value);
    }
}
