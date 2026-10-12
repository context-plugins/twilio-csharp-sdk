using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StreamEnumUpdateStatus>))]
public sealed record StreamEnumUpdateStatus : OpenStringEnum<StreamEnumUpdateStatus>
{
    private StreamEnumUpdateStatus(string value) : base(value)
    {
    }

    public static readonly StreamEnumUpdateStatus Stopped = new("stopped");

    public TResult Match<TResult>(Func<TResult> onStopped, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onStopped, Action<string> otherwise)
    {
        if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
