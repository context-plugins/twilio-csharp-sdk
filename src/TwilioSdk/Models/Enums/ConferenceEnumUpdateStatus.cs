using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ConferenceEnumUpdateStatus>))]
public sealed record ConferenceEnumUpdateStatus : OpenStringEnum<ConferenceEnumUpdateStatus>
{
    private ConferenceEnumUpdateStatus(string value) : base(value)
    {
    }

    public static readonly ConferenceEnumUpdateStatus Completed = new("completed");

    public TResult Match<TResult>(Func<TResult> onCompleted, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompleted, Action<string> otherwise)
    {
        if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
