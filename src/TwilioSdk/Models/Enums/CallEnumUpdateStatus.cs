using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CallEnumUpdateStatus>))]
public sealed record CallEnumUpdateStatus : OpenStringEnum<CallEnumUpdateStatus>
{
    private CallEnumUpdateStatus(string value) : base(value)
    {
    }

    public static readonly CallEnumUpdateStatus Canceled = new("canceled");

    public static readonly CallEnumUpdateStatus Completed = new("completed");

    public TResult Match<TResult>(Func<TResult> onCanceled,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Canceled => onCanceled(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onCanceled, Action onCompleted, Action<string> otherwise)
    {
        if (this == Canceled) onCanceled();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
