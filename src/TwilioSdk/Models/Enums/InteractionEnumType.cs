using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The Type of the Interaction. Can be: <c>message</c>, <c>voice</c> or <c>unknown</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InteractionEnumType>))]
public sealed record InteractionEnumType : OpenStringEnum<InteractionEnumType>
{
    private InteractionEnumType(string value) : base(value)
    {
    }

    public static readonly InteractionEnumType Message = new("message");

    public static readonly InteractionEnumType Voice = new("voice");

    public static readonly InteractionEnumType Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onMessage,
        Func<TResult> onVoice,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Message => onMessage(),
            _ when this == Voice => onVoice(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onMessage, Action onVoice, Action onUnknown, Action<string> otherwise)
    {
        if (this == Message) onMessage();
        else if (this == Voice) onVoice();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
