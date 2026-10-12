using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Type of Participant in the Conversation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type11>))]
public sealed record Type11 : OpenStringEnum<Type11>
{
    private Type11(string value) : base(value)
    {
    }

    public static readonly Type11 HumanAgent = new("HUMAN_AGENT");

    public static readonly Type11 Customer = new("CUSTOMER");

    public static readonly Type11 AiAgent = new("AI_AGENT");

    public TResult Match<TResult>(Func<TResult> onHumanAgent,
        Func<TResult> onCustomer,
        Func<TResult> onAiAgent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HumanAgent => onHumanAgent(),
            _ when this == Customer => onCustomer(),
            _ when this == AiAgent => onAiAgent(),
            _ => otherwise(Value)
        };

    public void Match(Action onHumanAgent, Action onCustomer, Action onAiAgent, Action<string> otherwise)
    {
        if (this == HumanAgent) onHumanAgent();
        else if (this == Customer) onCustomer();
        else if (this == AiAgent) onAiAgent();
        else otherwise(Value);
    }
}
