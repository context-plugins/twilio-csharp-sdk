using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CampaignFrequency>))]
public sealed record CampaignFrequency : OpenStringEnum<CampaignFrequency>
{
    private CampaignFrequency(string value) : base(value)
    {
    }

    public static readonly CampaignFrequency OneMessagePerSignup = new("ONE_MESSAGE_PER_SIGNUP");

    public static readonly CampaignFrequency LimitedNumberOfMessagesPerSignup = new(
        "LIMITED_NUMBER_OF_MESSAGES_PER_SIGNUP");

    public static readonly CampaignFrequency LimitedNumberOfMessagesAtRecurringIntervals = new(
        "LIMITED_NUMBER_OF_MESSAGES_AT_RECURRING_INTERVALS");

    public static readonly CampaignFrequency VariableNumberOfMessagesAtUnpredictableIntervals = new(
        "VARIABLE_NUMBER_OF_MESSAGES_AT_UNPREDICTABLE_INTERVALS");

    public static readonly CampaignFrequency LimitedNumberOfMessagesInResponseToKeywords = new(
        "LIMITED_NUMBER_OF_MESSAGES_IN_RESPONSE_TO_KEYWORDS");

    public TResult Match<TResult>(Func<TResult> onOneMessagePerSignup,
        Func<TResult> onLimitedNumberOfMessagesPerSignup,
        Func<TResult> onLimitedNumberOfMessagesAtRecurringIntervals,
        Func<TResult> onVariableNumberOfMessagesAtUnpredictableIntervals,
        Func<TResult> onLimitedNumberOfMessagesInResponseToKeywords,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OneMessagePerSignup => onOneMessagePerSignup(),
            _ when this == LimitedNumberOfMessagesPerSignup => onLimitedNumberOfMessagesPerSignup(),
            _ when this ==
                LimitedNumberOfMessagesAtRecurringIntervals => onLimitedNumberOfMessagesAtRecurringIntervals(),
            _ when this ==
                VariableNumberOfMessagesAtUnpredictableIntervals => onVariableNumberOfMessagesAtUnpredictableIntervals(),
            _ when this ==
                LimitedNumberOfMessagesInResponseToKeywords => onLimitedNumberOfMessagesInResponseToKeywords(),
            _ => otherwise(Value)
        };

    public void Match(Action onOneMessagePerSignup,
        Action onLimitedNumberOfMessagesPerSignup,
        Action onLimitedNumberOfMessagesAtRecurringIntervals,
        Action onVariableNumberOfMessagesAtUnpredictableIntervals,
        Action onLimitedNumberOfMessagesInResponseToKeywords,
        Action<string> otherwise)
    {
        if (this == OneMessagePerSignup) onOneMessagePerSignup();
        else if (this == LimitedNumberOfMessagesPerSignup) onLimitedNumberOfMessagesPerSignup();
        else if (this == LimitedNumberOfMessagesAtRecurringIntervals) onLimitedNumberOfMessagesAtRecurringIntervals();
        else if (this ==
            VariableNumberOfMessagesAtUnpredictableIntervals) onVariableNumberOfMessagesAtUnpredictableIntervals();
        else if (this == LimitedNumberOfMessagesInResponseToKeywords) onLimitedNumberOfMessagesInResponseToKeywords();
        else otherwise(Value);
    }
}
