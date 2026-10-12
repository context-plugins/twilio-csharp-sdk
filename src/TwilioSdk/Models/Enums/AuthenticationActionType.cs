using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AuthenticationActionType>))]
public sealed record AuthenticationActionType : OpenStringEnum<AuthenticationActionType>
{
    private AuthenticationActionType(string value) : base(value)
    {
    }

    public static readonly AuthenticationActionType CopyCode = new("COPY_CODE");

    public TResult Match<TResult>(Func<TResult> onCopyCode, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CopyCode => onCopyCode(),
            _ => otherwise(Value)
        };

    public void Match(Action onCopyCode, Action<string> otherwise)
    {
        if (this == CopyCode) onCopyCode();
        else otherwise(Value);
    }
}
