using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the hosted number order. Can be: <c>twilio-processing</c>, <c>received</c>, <c>pending-verification</c>, <c>verified</c>, <c>pending-loa</c>, <c>carrier-processing</c>, <c>testing</c>, <c>completed</c>, <c>failed</c>, or <c>action-required</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HostedNumberOrderEnumStatus>))]
public sealed record HostedNumberOrderEnumStatus : OpenStringEnum<HostedNumberOrderEnumStatus>
{
    private HostedNumberOrderEnumStatus(string value) : base(value)
    {
    }

    public static readonly HostedNumberOrderEnumStatus TwilioProcessing = new("twilio-processing");

    public static readonly HostedNumberOrderEnumStatus Received = new("received");

    public static readonly HostedNumberOrderEnumStatus PendingVerification = new("pending-verification");

    public static readonly HostedNumberOrderEnumStatus Verified = new("verified");

    public static readonly HostedNumberOrderEnumStatus PendingLoa = new("pending-loa");

    public static readonly HostedNumberOrderEnumStatus CarrierProcessing = new("carrier-processing");

    public static readonly HostedNumberOrderEnumStatus Testing = new("testing");

    public static readonly HostedNumberOrderEnumStatus Completed = new("completed");

    public static readonly HostedNumberOrderEnumStatus Failed = new("failed");

    public static readonly HostedNumberOrderEnumStatus ActionRequired = new("action-required");

    public TResult Match<TResult>(Func<TResult> onTwilioProcessing,
        Func<TResult> onReceived,
        Func<TResult> onPendingVerification,
        Func<TResult> onVerified,
        Func<TResult> onPendingLoa,
        Func<TResult> onCarrierProcessing,
        Func<TResult> onTesting,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onActionRequired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TwilioProcessing => onTwilioProcessing(),
            _ when this == Received => onReceived(),
            _ when this == PendingVerification => onPendingVerification(),
            _ when this == Verified => onVerified(),
            _ when this == PendingLoa => onPendingLoa(),
            _ when this == CarrierProcessing => onCarrierProcessing(),
            _ when this == Testing => onTesting(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == ActionRequired => onActionRequired(),
            _ => otherwise(Value)
        };

    public void Match(Action onTwilioProcessing,
        Action onReceived,
        Action onPendingVerification,
        Action onVerified,
        Action onPendingLoa,
        Action onCarrierProcessing,
        Action onTesting,
        Action onCompleted,
        Action onFailed,
        Action onActionRequired,
        Action<string> otherwise)
    {
        if (this == TwilioProcessing) onTwilioProcessing();
        else if (this == Received) onReceived();
        else if (this == PendingVerification) onPendingVerification();
        else if (this == Verified) onVerified();
        else if (this == PendingLoa) onPendingLoa();
        else if (this == CarrierProcessing) onCarrierProcessing();
        else if (this == Testing) onTesting();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == ActionRequired) onActionRequired();
        else otherwise(Value);
    }
}
