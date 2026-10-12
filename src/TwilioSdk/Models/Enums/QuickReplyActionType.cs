using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<QuickReplyActionType>))]
public sealed record QuickReplyActionType : OpenStringEnum<QuickReplyActionType>
{
    private QuickReplyActionType(string value) : base(value)
    {
    }

    public static readonly QuickReplyActionType QuickReply = new("QUICK_REPLY");

    public TResult Match<TResult>(Func<TResult> onQuickReply, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == QuickReply => onQuickReply(),
            _ => otherwise(Value)
        };

    public void Match(Action onQuickReply, Action<string> otherwise)
    {
        if (this == QuickReply) onQuickReply();
        else otherwise(Value);
    }
}
