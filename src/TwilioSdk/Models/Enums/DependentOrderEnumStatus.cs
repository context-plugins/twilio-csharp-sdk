using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the hosted number order. Can be: <c>twilio-processing</c>, <c>received</c>, <c>pending-verification</c>, <c>verified</c>, <c>pending-loa</c>, <c>carrier-processing</c>, <c>testing</c>, <c>completed</c>, <c>failed</c>, or <c>action-required</c>., Status of this resource. It can hold one of the values: 1. Twilio Processing 2. Received, 3. Pending LOA, 4. Carrier Processing, 5. Completed, 6. Action Required, 7. Failed. See the <see href="https://www.twilio.com/docs/phone-numbers/hosted-numbers/hosted-numbers-api/hosted-number-order-resource#status-values">HostedNumberOrders Status Values</see> section for more information on each of these statuses.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DependentOrderEnumStatus>))]
public sealed record DependentOrderEnumStatus : OpenStringEnum<DependentOrderEnumStatus>
{
    private DependentOrderEnumStatus(string value) : base(value)
    {
    }

    public static readonly DependentOrderEnumStatus TwilioProcessing = new("twilio-processing");

    public static readonly DependentOrderEnumStatus Received = new("received");

    public static readonly DependentOrderEnumStatus PendingVerification = new("pending-verification");

    public static readonly DependentOrderEnumStatus Verified = new("verified");

    public static readonly DependentOrderEnumStatus PendingLoa = new("pending-loa");

    public static readonly DependentOrderEnumStatus CarrierProcessing = new("carrier-processing");

    public static readonly DependentOrderEnumStatus Testing = new("testing");

    public static readonly DependentOrderEnumStatus Completed = new("completed");

    public static readonly DependentOrderEnumStatus Failed = new("failed");

    public static readonly DependentOrderEnumStatus ActionRequired = new("action-required");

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
