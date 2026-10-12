using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The type of business identity.  Can be <c>direct customer</c> or <c>ISV</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComplianceRegistrationEnumBusinessIdentityType>))]
public sealed record ComplianceRegistrationEnumBusinessIdentityType : OpenStringEnum<ComplianceRegistrationEnumBusinessIdentityType>
{
    private ComplianceRegistrationEnumBusinessIdentityType(string value) : base(value)
    {
    }

    public static readonly ComplianceRegistrationEnumBusinessIdentityType DirectCustomer = new("direct_customer");

    public static readonly ComplianceRegistrationEnumBusinessIdentityType IsvResellerOrPartner = new(
        "isv_reseller_or_partner");

    public static readonly ComplianceRegistrationEnumBusinessIdentityType Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onDirectCustomer,
        Func<TResult> onIsvResellerOrPartner,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectCustomer => onDirectCustomer(),
            _ when this == IsvResellerOrPartner => onIsvResellerOrPartner(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectCustomer,
        Action onIsvResellerOrPartner,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == DirectCustomer) onDirectCustomer();
        else if (this == IsvResellerOrPartner) onIsvResellerOrPartner();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
