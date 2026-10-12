using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AnnotationEnumConnectivityIssue>))]
public sealed record AnnotationEnumConnectivityIssue : OpenStringEnum<AnnotationEnumConnectivityIssue>
{
    private AnnotationEnumConnectivityIssue(string value) : base(value)
    {
    }

    public static readonly AnnotationEnumConnectivityIssue UnknownConnectivityIssue = new("unknown_connectivity_issue");

    public static readonly AnnotationEnumConnectivityIssue NoConnectivityIssue = new("no_connectivity_issue");

    public static readonly AnnotationEnumConnectivityIssue InvalidNumber = new("invalid_number");

    public static readonly AnnotationEnumConnectivityIssue CallerId = new("caller_id");

    public static readonly AnnotationEnumConnectivityIssue DroppedCall = new("dropped_call");

    public static readonly AnnotationEnumConnectivityIssue NumberReachability = new("number_reachability");

    public TResult Match<TResult>(Func<TResult> onUnknownConnectivityIssue,
        Func<TResult> onNoConnectivityIssue,
        Func<TResult> onInvalidNumber,
        Func<TResult> onCallerId,
        Func<TResult> onDroppedCall,
        Func<TResult> onNumberReachability,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UnknownConnectivityIssue => onUnknownConnectivityIssue(),
            _ when this == NoConnectivityIssue => onNoConnectivityIssue(),
            _ when this == InvalidNumber => onInvalidNumber(),
            _ when this == CallerId => onCallerId(),
            _ when this == DroppedCall => onDroppedCall(),
            _ when this == NumberReachability => onNumberReachability(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknownConnectivityIssue,
        Action onNoConnectivityIssue,
        Action onInvalidNumber,
        Action onCallerId,
        Action onDroppedCall,
        Action onNumberReachability,
        Action<string> otherwise)
    {
        if (this == UnknownConnectivityIssue) onUnknownConnectivityIssue();
        else if (this == NoConnectivityIssue) onNoConnectivityIssue();
        else if (this == InvalidNumber) onInvalidNumber();
        else if (this == CallerId) onCallerId();
        else if (this == DroppedCall) onDroppedCall();
        else if (this == NumberReachability) onNumberReachability();
        else otherwise(Value);
    }
}
