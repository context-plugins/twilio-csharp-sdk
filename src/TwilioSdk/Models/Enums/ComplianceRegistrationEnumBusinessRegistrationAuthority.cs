using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The authority that registered the business
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComplianceRegistrationEnumBusinessRegistrationAuthority>))]
public sealed record ComplianceRegistrationEnumBusinessRegistrationAuthority : OpenStringEnum<ComplianceRegistrationEnumBusinessRegistrationAuthority>
{
    private ComplianceRegistrationEnumBusinessRegistrationAuthority(string value) : base(value)
    {
    }

    public static readonly ComplianceRegistrationEnumBusinessRegistrationAuthority UkCrn = new("UK:CRN");

    public static readonly ComplianceRegistrationEnumBusinessRegistrationAuthority UsEin = new("US:EIN");

    public static readonly ComplianceRegistrationEnumBusinessRegistrationAuthority CaCbn = new("CA:CBN");

    public static readonly ComplianceRegistrationEnumBusinessRegistrationAuthority AuAcn = new("AU:ACN");

    public static readonly ComplianceRegistrationEnumBusinessRegistrationAuthority Other = new("Other");

    public TResult Match<TResult>(Func<TResult> onUkCrn,
        Func<TResult> onUsEin,
        Func<TResult> onCaCbn,
        Func<TResult> onAuAcn,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UkCrn => onUkCrn(),
            _ when this == UsEin => onUsEin(),
            _ when this == CaCbn => onCaCbn(),
            _ when this == AuAcn => onAuAcn(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onUkCrn,
        Action onUsEin,
        Action onCaCbn,
        Action onAuAcn,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == UkCrn) onUkCrn();
        else if (this == UsEin) onUsEin();
        else if (this == CaCbn) onCaCbn();
        else if (this == AuAcn) onAuAcn();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
