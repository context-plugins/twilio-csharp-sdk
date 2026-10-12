using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type3>))]
public sealed record Type3 : OpenStringEnum<Type3>
{
    private Type3(string value) : base(value)
    {
    }

    public static readonly Type3 HumanAgent = new("HUMAN_AGENT");

    public static readonly Type3 Customer = new("CUSTOMER");

    public static readonly Type3 AiAgent = new("AI_AGENT");

    public static readonly Type3 Agent = new("AGENT");

    public static readonly Type3 Unknown = new("UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onHumanAgent,
        Func<TResult> onCustomer,
        Func<TResult> onAiAgent,
        Func<TResult> onAgent,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HumanAgent => onHumanAgent(),
            _ when this == Customer => onCustomer(),
            _ when this == AiAgent => onAiAgent(),
            _ when this == Agent => onAgent(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onHumanAgent,
        Action onCustomer,
        Action onAiAgent,
        Action onAgent,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == HumanAgent) onHumanAgent();
        else if (this == Customer) onCustomer();
        else if (this == AiAgent) onAiAgent();
        else if (this == Agent) onAgent();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
