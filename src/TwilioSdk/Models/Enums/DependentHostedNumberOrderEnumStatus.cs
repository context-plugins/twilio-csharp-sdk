using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Status of an instance resource. It can hold one of the values: 1. opened 2. signing, 3. signed LOA, 4. canceled, 5. failed. See the section entitled <see href="https://www.twilio.com/docs/phone-numbers/hosted-numbers/hosted-numbers-api/authorization-document-resource#status-values">Status Values</see> for more information on each of these statuses.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DependentHostedNumberOrderEnumStatus>))]
public sealed record DependentHostedNumberOrderEnumStatus : OpenStringEnum<DependentHostedNumberOrderEnumStatus>
{
    private DependentHostedNumberOrderEnumStatus(string value) : base(value)
    {
    }

    public static readonly DependentHostedNumberOrderEnumStatus Received = new("received");

    public static readonly DependentHostedNumberOrderEnumStatus Verified = new("verified");

    public static readonly DependentHostedNumberOrderEnumStatus PendingLoa = new("pending-loa");

    public static readonly DependentHostedNumberOrderEnumStatus CarrierProcessing = new("carrier-processing");

    public static readonly DependentHostedNumberOrderEnumStatus Completed = new("completed");

    public static readonly DependentHostedNumberOrderEnumStatus Failed = new("failed");

    public static readonly DependentHostedNumberOrderEnumStatus ActionRequired = new("action-required");

    public TResult Match<TResult>(Func<TResult> onReceived,
        Func<TResult> onVerified,
        Func<TResult> onPendingLoa,
        Func<TResult> onCarrierProcessing,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onActionRequired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Received => onReceived(),
            _ when this == Verified => onVerified(),
            _ when this == PendingLoa => onPendingLoa(),
            _ when this == CarrierProcessing => onCarrierProcessing(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == ActionRequired => onActionRequired(),
            _ => otherwise(Value)
        };

    public void Match(Action onReceived,
        Action onVerified,
        Action onPendingLoa,
        Action onCarrierProcessing,
        Action onCompleted,
        Action onFailed,
        Action onActionRequired,
        Action<string> otherwise)
    {
        if (this == Received) onReceived();
        else if (this == Verified) onVerified();
        else if (this == PendingLoa) onPendingLoa();
        else if (this == CarrierProcessing) onCarrierProcessing();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == ActionRequired) onActionRequired();
        else otherwise(Value);
    }
}
