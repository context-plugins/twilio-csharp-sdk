using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Indicates whether the current payment session should be cancelled or completed. When <c>cancel</c> the payment session is cancelled. When <c>complete</c>, Twilio sends the payment information to the selected Pay Connector for processing.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaymentsEnumStatus>))]
public sealed record PaymentsEnumStatus : OpenStringEnum<PaymentsEnumStatus>
{
    private PaymentsEnumStatus(string value) : base(value)
    {
    }

    public static readonly PaymentsEnumStatus Complete = new("complete");

    public static readonly PaymentsEnumStatus Cancel = new("cancel");

    public TResult Match<TResult>(Func<TResult> onComplete, Func<TResult> onCancel, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Complete => onComplete(),
            _ when this == Cancel => onCancel(),
            _ => otherwise(Value)
        };

    public void Match(Action onComplete, Action onCancel, Action<string> otherwise)
    {
        if (this == Complete) onComplete();
        else if (this == Cancel) onCancel();
        else otherwise(Value);
    }
}
