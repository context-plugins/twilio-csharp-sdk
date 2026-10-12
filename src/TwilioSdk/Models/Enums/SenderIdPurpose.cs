using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Purpose for using Sender ID
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SenderIdPurpose>))]
public sealed record SenderIdPurpose : OpenStringEnum<SenderIdPurpose>
{
    private SenderIdPurpose(string value) : base(value)
    {
    }

    public static readonly SenderIdPurpose Transactional = new("TRANSACTIONAL");

    public static readonly SenderIdPurpose Promotional = new("PROMOTIONAL");

    public TResult Match<TResult>(Func<TResult> onTransactional,
        Func<TResult> onPromotional,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Transactional => onTransactional(),
            _ when this == Promotional => onPromotional(),
            _ => otherwise(Value)
        };

    public void Match(Action onTransactional, Action onPromotional, Action<string> otherwise)
    {
        if (this == Transactional) onTransactional();
        else if (this == Promotional) onPromotional();
        else otherwise(Value);
    }
}
