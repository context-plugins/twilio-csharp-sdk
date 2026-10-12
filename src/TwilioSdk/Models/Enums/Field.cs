using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Field>))]
public sealed record Field : OpenStringEnum<Field>
{
    private Field(string value) : base(value)
    {
    }

    public static readonly Field CallerName = new("caller_name");

    public static readonly Field SimSwap = new("sim_swap");

    public static readonly Field CallForwarding = new("call_forwarding");

    public static readonly Field LineTypeIntelligence = new("line_type_intelligence");

    public static readonly Field LineStatus = new("line_status");

    public static readonly Field IdentityMatch = new("identity_match");

    public static readonly Field ReassignedNumber = new("reassigned_number");

    public static readonly Field SmsPumpingRisk = new("sms_pumping_risk");

    public TResult Match<TResult>(Func<TResult> onCallerName,
        Func<TResult> onSimSwap,
        Func<TResult> onCallForwarding,
        Func<TResult> onLineTypeIntelligence,
        Func<TResult> onLineStatus,
        Func<TResult> onIdentityMatch,
        Func<TResult> onReassignedNumber,
        Func<TResult> onSmsPumpingRisk,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CallerName => onCallerName(),
            _ when this == SimSwap => onSimSwap(),
            _ when this == CallForwarding => onCallForwarding(),
            _ when this == LineTypeIntelligence => onLineTypeIntelligence(),
            _ when this == LineStatus => onLineStatus(),
            _ when this == IdentityMatch => onIdentityMatch(),
            _ when this == ReassignedNumber => onReassignedNumber(),
            _ when this == SmsPumpingRisk => onSmsPumpingRisk(),
            _ => otherwise(Value)
        };

    public void Match(Action onCallerName,
        Action onSimSwap,
        Action onCallForwarding,
        Action onLineTypeIntelligence,
        Action onLineStatus,
        Action onIdentityMatch,
        Action onReassignedNumber,
        Action onSmsPumpingRisk,
        Action<string> otherwise)
    {
        if (this == CallerName) onCallerName();
        else if (this == SimSwap) onSimSwap();
        else if (this == CallForwarding) onCallForwarding();
        else if (this == LineTypeIntelligence) onLineTypeIntelligence();
        else if (this == LineStatus) onLineStatus();
        else if (this == IdentityMatch) onIdentityMatch();
        else if (this == ReassignedNumber) onReassignedNumber();
        else if (this == SmsPumpingRisk) onSmsPumpingRisk();
        else otherwise(Value);
    }
}
