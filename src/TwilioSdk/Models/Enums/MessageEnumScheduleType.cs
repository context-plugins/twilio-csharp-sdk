using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// For Messaging Services only: Include this parameter with a value of <c>fixed</c> in conjuction with the <c>send_time</c> parameter in order to <see href="https://www.twilio.com/docs/messaging/features/message-scheduling">schedule a Message</see>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MessageEnumScheduleType>))]
public sealed record MessageEnumScheduleType : OpenStringEnum<MessageEnumScheduleType>
{
    private MessageEnumScheduleType(string value) : base(value)
    {
    }

    public static readonly MessageEnumScheduleType Fixed = new("fixed");

    public TResult Match<TResult>(Func<TResult> onFixed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fixed => onFixed(),
            _ => otherwise(Value)
        };

    public void Match(Action onFixed, Action<string> otherwise)
    {
        if (this == Fixed) onFixed();
        else otherwise(Value);
    }
}
