using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The metric this rule is associated with.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FlexInsightsRulesEnumMetricId>))]
public sealed record FlexInsightsRulesEnumMetricId : OpenStringEnum<FlexInsightsRulesEnumMetricId>
{
    private FlexInsightsRulesEnumMetricId(string value) : base(value)
    {
    }

    public static readonly FlexInsightsRulesEnumMetricId ActiveNow = new("Active (Now)");

    public static readonly FlexInsightsRulesEnumMetricId WaitingNow = new("Waiting (Now)");

    public static readonly FlexInsightsRulesEnumMetricId AvailableAgentsNow = new("Available Agents (Now)");

    public static readonly FlexInsightsRulesEnumMetricId OfflineAgentsNow = new("Offline Agents (Now)");

    public static readonly FlexInsightsRulesEnumMetricId UnavailableAgentsNow = new("Unavailable Agents (Now)");

    public static readonly FlexInsightsRulesEnumMetricId Abandoned30Min = new("Abandoned (30 min)");

    public static readonly FlexInsightsRulesEnumMetricId AbandonedToday = new("Abandoned (Today)");

    public static readonly FlexInsightsRulesEnumMetricId Accepted30Min = new("Accepted (30 min)");

    public static readonly FlexInsightsRulesEnumMetricId AcceptedToday = new("Accepted (Today)");

    public static readonly FlexInsightsRulesEnumMetricId AvgSpeedOfAnswerToday = new("Avg. Speed of Answer (Today)");

    public static readonly FlexInsightsRulesEnumMetricId AvgHandleTimeToday = new("Avg. Handle Time (Today)");

    public static readonly FlexInsightsRulesEnumMetricId MissedInvitations30Min = new("Missed Invitations (30 min)");

    public static readonly FlexInsightsRulesEnumMetricId MissedInvitationsToday = new("Missed Invitations (Today)");

    public static readonly FlexInsightsRulesEnumMetricId Sla30Min = new("SLA (30 min)");

    public static readonly FlexInsightsRulesEnumMetricId SlaToday = new("SLA (Today)");

    public static readonly FlexInsightsRulesEnumMetricId LongestAvailableAgentNow = new(
        "Longest Available Agent (Now)");

    public static readonly FlexInsightsRulesEnumMetricId LongestNow = new("Longest (Now)");

    public TResult Match<TResult>(Func<TResult> onActiveNow,
        Func<TResult> onWaitingNow,
        Func<TResult> onAvailableAgentsNow,
        Func<TResult> onOfflineAgentsNow,
        Func<TResult> onUnavailableAgentsNow,
        Func<TResult> onAbandoned30Min,
        Func<TResult> onAbandonedToday,
        Func<TResult> onAccepted30Min,
        Func<TResult> onAcceptedToday,
        Func<TResult> onAvgSpeedOfAnswerToday,
        Func<TResult> onAvgHandleTimeToday,
        Func<TResult> onMissedInvitations30Min,
        Func<TResult> onMissedInvitationsToday,
        Func<TResult> onSla30Min,
        Func<TResult> onSlaToday,
        Func<TResult> onLongestAvailableAgentNow,
        Func<TResult> onLongestNow,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ActiveNow => onActiveNow(),
            _ when this == WaitingNow => onWaitingNow(),
            _ when this == AvailableAgentsNow => onAvailableAgentsNow(),
            _ when this == OfflineAgentsNow => onOfflineAgentsNow(),
            _ when this == UnavailableAgentsNow => onUnavailableAgentsNow(),
            _ when this == Abandoned30Min => onAbandoned30Min(),
            _ when this == AbandonedToday => onAbandonedToday(),
            _ when this == Accepted30Min => onAccepted30Min(),
            _ when this == AcceptedToday => onAcceptedToday(),
            _ when this == AvgSpeedOfAnswerToday => onAvgSpeedOfAnswerToday(),
            _ when this == AvgHandleTimeToday => onAvgHandleTimeToday(),
            _ when this == MissedInvitations30Min => onMissedInvitations30Min(),
            _ when this == MissedInvitationsToday => onMissedInvitationsToday(),
            _ when this == Sla30Min => onSla30Min(),
            _ when this == SlaToday => onSlaToday(),
            _ when this == LongestAvailableAgentNow => onLongestAvailableAgentNow(),
            _ when this == LongestNow => onLongestNow(),
            _ => otherwise(Value)
        };

    public void Match(Action onActiveNow,
        Action onWaitingNow,
        Action onAvailableAgentsNow,
        Action onOfflineAgentsNow,
        Action onUnavailableAgentsNow,
        Action onAbandoned30Min,
        Action onAbandonedToday,
        Action onAccepted30Min,
        Action onAcceptedToday,
        Action onAvgSpeedOfAnswerToday,
        Action onAvgHandleTimeToday,
        Action onMissedInvitations30Min,
        Action onMissedInvitationsToday,
        Action onSla30Min,
        Action onSlaToday,
        Action onLongestAvailableAgentNow,
        Action onLongestNow,
        Action<string> otherwise)
    {
        if (this == ActiveNow) onActiveNow();
        else if (this == WaitingNow) onWaitingNow();
        else if (this == AvailableAgentsNow) onAvailableAgentsNow();
        else if (this == OfflineAgentsNow) onOfflineAgentsNow();
        else if (this == UnavailableAgentsNow) onUnavailableAgentsNow();
        else if (this == Abandoned30Min) onAbandoned30Min();
        else if (this == AbandonedToday) onAbandonedToday();
        else if (this == Accepted30Min) onAccepted30Min();
        else if (this == AcceptedToday) onAcceptedToday();
        else if (this == AvgSpeedOfAnswerToday) onAvgSpeedOfAnswerToday();
        else if (this == AvgHandleTimeToday) onAvgHandleTimeToday();
        else if (this == MissedInvitations30Min) onMissedInvitations30Min();
        else if (this == MissedInvitationsToday) onMissedInvitationsToday();
        else if (this == Sla30Min) onSla30Min();
        else if (this == SlaToday) onSlaToday();
        else if (this == LongestAvailableAgentNow) onLongestAvailableAgentNow();
        else if (this == LongestNow) onLongestNow();
        else otherwise(Value);
    }
}
