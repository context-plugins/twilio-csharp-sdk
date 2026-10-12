using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CustomerCareChannel>))]
public sealed record CustomerCareChannel : OpenStringEnum<CustomerCareChannel>
{
    private CustomerCareChannel(string value) : base(value)
    {
    }

    public static readonly CustomerCareChannel TollFreeNumber = new("TOLL_FREE_NUMBER");

    public static readonly CustomerCareChannel Email = new("EMAIL");

    public TResult Match<TResult>(Func<TResult> onTollFreeNumber,
        Func<TResult> onEmail,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TollFreeNumber => onTollFreeNumber(),
            _ when this == Email => onEmail(),
            _ => otherwise(Value)
        };

    public void Match(Action onTollFreeNumber, Action onEmail, Action<string> otherwise)
    {
        if (this == TollFreeNumber) onTollFreeNumber();
        else if (this == Email) onEmail();
        else otherwise(Value);
    }
}
