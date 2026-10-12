using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The organizational authority for business registrations. Required for all business types except SOLE_PROPRIETOR.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TollfreeVerificationEnumBusinessRegistrationAuthority>))]
public sealed record TollfreeVerificationEnumBusinessRegistrationAuthority : OpenStringEnum<TollfreeVerificationEnumBusinessRegistrationAuthority>
{
    private TollfreeVerificationEnumBusinessRegistrationAuthority(string value) : base(value)
    {
    }

    public static readonly TollfreeVerificationEnumBusinessRegistrationAuthority Ein = new("EIN");

    public static readonly TollfreeVerificationEnumBusinessRegistrationAuthority Cbn = new("CBN");

    public static readonly TollfreeVerificationEnumBusinessRegistrationAuthority Crn = new("CRN");

    public static readonly TollfreeVerificationEnumBusinessRegistrationAuthority ProvincialNumber = new(
        "PROVINCIAL_NUMBER");

    public static readonly TollfreeVerificationEnumBusinessRegistrationAuthority Vat = new("VAT");

    public static readonly TollfreeVerificationEnumBusinessRegistrationAuthority Acn = new("ACN");

    public static readonly TollfreeVerificationEnumBusinessRegistrationAuthority Abn = new("ABN");

    public static readonly TollfreeVerificationEnumBusinessRegistrationAuthority Brn = new("BRN");

    public static readonly TollfreeVerificationEnumBusinessRegistrationAuthority Siren = new("SIREN");

    public static readonly TollfreeVerificationEnumBusinessRegistrationAuthority Siret = new("SIRET");

    public static readonly TollfreeVerificationEnumBusinessRegistrationAuthority Nzbn = new("NZBN");

    public static readonly TollfreeVerificationEnumBusinessRegistrationAuthority UStIdNr = new("USt-IdNr");

    public static readonly TollfreeVerificationEnumBusinessRegistrationAuthority Cif = new("CIF");

    public static readonly TollfreeVerificationEnumBusinessRegistrationAuthority Nif = new("NIF");

    public static readonly TollfreeVerificationEnumBusinessRegistrationAuthority Cnpj = new("CNPJ");

    public static readonly TollfreeVerificationEnumBusinessRegistrationAuthority Uid = new("UID");

    public static readonly TollfreeVerificationEnumBusinessRegistrationAuthority Neq = new("NEQ");

    public static readonly TollfreeVerificationEnumBusinessRegistrationAuthority Other = new("OTHER");

    public TResult Match<TResult>(Func<TResult> onEin,
        Func<TResult> onCbn,
        Func<TResult> onCrn,
        Func<TResult> onProvincialNumber,
        Func<TResult> onVat,
        Func<TResult> onAcn,
        Func<TResult> onAbn,
        Func<TResult> onBrn,
        Func<TResult> onSiren,
        Func<TResult> onSiret,
        Func<TResult> onNzbn,
        Func<TResult> onUStIdNr,
        Func<TResult> onCif,
        Func<TResult> onNif,
        Func<TResult> onCnpj,
        Func<TResult> onUid,
        Func<TResult> onNeq,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ein => onEin(),
            _ when this == Cbn => onCbn(),
            _ when this == Crn => onCrn(),
            _ when this == ProvincialNumber => onProvincialNumber(),
            _ when this == Vat => onVat(),
            _ when this == Acn => onAcn(),
            _ when this == Abn => onAbn(),
            _ when this == Brn => onBrn(),
            _ when this == Siren => onSiren(),
            _ when this == Siret => onSiret(),
            _ when this == Nzbn => onNzbn(),
            _ when this == UStIdNr => onUStIdNr(),
            _ when this == Cif => onCif(),
            _ when this == Nif => onNif(),
            _ when this == Cnpj => onCnpj(),
            _ when this == Uid => onUid(),
            _ when this == Neq => onNeq(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onEin,
        Action onCbn,
        Action onCrn,
        Action onProvincialNumber,
        Action onVat,
        Action onAcn,
        Action onAbn,
        Action onBrn,
        Action onSiren,
        Action onSiret,
        Action onNzbn,
        Action onUStIdNr,
        Action onCif,
        Action onNif,
        Action onCnpj,
        Action onUid,
        Action onNeq,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == Ein) onEin();
        else if (this == Cbn) onCbn();
        else if (this == Crn) onCrn();
        else if (this == ProvincialNumber) onProvincialNumber();
        else if (this == Vat) onVat();
        else if (this == Acn) onAcn();
        else if (this == Abn) onAbn();
        else if (this == Brn) onBrn();
        else if (this == Siren) onSiren();
        else if (this == Siret) onSiret();
        else if (this == Nzbn) onNzbn();
        else if (this == UStIdNr) onUStIdNr();
        else if (this == Cif) onCif();
        else if (this == Nif) onNif();
        else if (this == Cnpj) onCnpj();
        else if (this == Uid) onUid();
        else if (this == Neq) onNeq();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
