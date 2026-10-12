using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InsightsConversationalAiEnumScoreId>))]
public sealed record InsightsConversationalAiEnumScoreId : OpenStringEnum<InsightsConversationalAiEnumScoreId>
{
    private InsightsConversationalAiEnumScoreId(string value) : base(value)
    {
    }

    public static readonly InsightsConversationalAiEnumScoreId PredictedCsat = new("~predicted-csat");

    public static readonly InsightsConversationalAiEnumScoreId AgentExperience = new("~agent-experience");

    public static readonly InsightsConversationalAiEnumScoreId CustomerEffort = new("~customer-effort");

    public static readonly InsightsConversationalAiEnumScoreId MultitouchRisk = new("~multitouch-risk");

    public TResult Match<TResult>(Func<TResult> onPredictedCsat,
        Func<TResult> onAgentExperience,
        Func<TResult> onCustomerEffort,
        Func<TResult> onMultitouchRisk,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PredictedCsat => onPredictedCsat(),
            _ when this == AgentExperience => onAgentExperience(),
            _ when this == CustomerEffort => onCustomerEffort(),
            _ when this == MultitouchRisk => onMultitouchRisk(),
            _ => otherwise(Value)
        };

    public void Match(Action onPredictedCsat,
        Action onAgentExperience,
        Action onCustomerEffort,
        Action onMultitouchRisk,
        Action<string> otherwise)
    {
        if (this == PredictedCsat) onPredictedCsat();
        else if (this == AgentExperience) onAgentExperience();
        else if (this == CustomerEffort) onCustomerEffort();
        else if (this == MultitouchRisk) onMultitouchRisk();
        else otherwise(Value);
    }
}
