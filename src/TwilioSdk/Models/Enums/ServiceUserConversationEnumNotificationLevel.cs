using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The Notification Level of this User Conversation. One of <c>default</c> or <c>muted</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceUserConversationEnumNotificationLevel>))]
public sealed record ServiceUserConversationEnumNotificationLevel : OpenStringEnum<ServiceUserConversationEnumNotificationLevel>
{
    private ServiceUserConversationEnumNotificationLevel(string value) : base(value)
    {
    }

    public static readonly ServiceUserConversationEnumNotificationLevel Default = new("default");

    public static readonly ServiceUserConversationEnumNotificationLevel Muted = new("muted");

    public TResult Match<TResult>(Func<TResult> onDefault, Func<TResult> onMuted, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Muted => onMuted(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onMuted, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Muted) onMuted();
        else otherwise(Value);
    }
}
