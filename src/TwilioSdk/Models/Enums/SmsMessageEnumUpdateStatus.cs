using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SmsMessageEnumUpdateStatus>))]
public sealed record SmsMessageEnumUpdateStatus : OpenStringEnum<SmsMessageEnumUpdateStatus>
{
    private SmsMessageEnumUpdateStatus(string value) : base(value)
    {
    }

    public static readonly SmsMessageEnumUpdateStatus Canceled = new("canceled");

    public TResult Match<TResult>(Func<TResult> onCanceled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onCanceled, Action<string> otherwise)
    {
        if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}
