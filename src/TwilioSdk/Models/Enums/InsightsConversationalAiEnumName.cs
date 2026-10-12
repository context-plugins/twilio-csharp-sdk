using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InsightsConversationalAiEnumName>))]
public sealed record InsightsConversationalAiEnumName : OpenStringEnum<InsightsConversationalAiEnumName>
{
    private InsightsConversationalAiEnumName(string value) : base(value)
    {
    }

    public static readonly InsightsConversationalAiEnumName PredictiveScores = new("predictive_scores");

    public static readonly InsightsConversationalAiEnumName ChannelMetrics = new("channel_metrics");

    public static readonly InsightsConversationalAiEnumName AgentMetrics = new("agent_metrics");

    public static readonly InsightsConversationalAiEnumName QueueMetrics = new("queue_metrics");

    public static readonly InsightsConversationalAiEnumName AgentsCsatSummary = new("agents_csat_summary");

    public static readonly InsightsConversationalAiEnumName TopicMetrics = new("topic_metrics");

    public static readonly InsightsConversationalAiEnumName ConversationMetrics = new("conversation_metrics");

    public static readonly InsightsConversationalAiEnumName TrendMetrics = new("trend_metrics");

    public TResult Match<TResult>(Func<TResult> onPredictiveScores,
        Func<TResult> onChannelMetrics,
        Func<TResult> onAgentMetrics,
        Func<TResult> onQueueMetrics,
        Func<TResult> onAgentsCsatSummary,
        Func<TResult> onTopicMetrics,
        Func<TResult> onConversationMetrics,
        Func<TResult> onTrendMetrics,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PredictiveScores => onPredictiveScores(),
            _ when this == ChannelMetrics => onChannelMetrics(),
            _ when this == AgentMetrics => onAgentMetrics(),
            _ when this == QueueMetrics => onQueueMetrics(),
            _ when this == AgentsCsatSummary => onAgentsCsatSummary(),
            _ when this == TopicMetrics => onTopicMetrics(),
            _ when this == ConversationMetrics => onConversationMetrics(),
            _ when this == TrendMetrics => onTrendMetrics(),
            _ => otherwise(Value)
        };

    public void Match(Action onPredictiveScores,
        Action onChannelMetrics,
        Action onAgentMetrics,
        Action onQueueMetrics,
        Action onAgentsCsatSummary,
        Action onTopicMetrics,
        Action onConversationMetrics,
        Action onTrendMetrics,
        Action<string> otherwise)
    {
        if (this == PredictiveScores) onPredictiveScores();
        else if (this == ChannelMetrics) onChannelMetrics();
        else if (this == AgentMetrics) onAgentMetrics();
        else if (this == QueueMetrics) onQueueMetrics();
        else if (this == AgentsCsatSummary) onAgentsCsatSummary();
        else if (this == TopicMetrics) onTopicMetrics();
        else if (this == ConversationMetrics) onConversationMetrics();
        else if (this == TrendMetrics) onTrendMetrics();
        else otherwise(Value);
    }
}
