namespace TwilioSdk.Requests.LookupsV2PhoneNumber;

/// <summary>
/// The inputs of the FetchPhoneNumber3 operation.
/// </summary>
public sealed record FetchPhoneNumber3Request
{
    /// <summary>
    /// The phone number to lookup in E.164 or national format. Default country code is +1 (North America).
    /// </summary>
    public required string PhoneNumber { get; init; }

    /// <summary>
    /// A comma-separated list of fields to return. Possible values are validation, caller_name, sim_swap, call_forwarding, line_status, line_type_intelligence, identity_match, reassigned_number, sms_pumping_risk, phone_number_quality_score, pre_fill.
    /// </summary>
    public string? Fields { get; init; }

    /// <summary>
    /// The <see href="https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2">country code</see> used if the phone number provided is in national format.
    /// </summary>
    public string? CountryCode { get; init; }

    /// <summary>
    /// User’s first name. This query parameter is only used (optionally) for identity_match package requests.
    /// </summary>
    public string? FirstName { get; init; }

    /// <summary>
    /// User’s last name. This query parameter is only used (optionally) for identity_match package requests.
    /// </summary>
    public string? LastName { get; init; }

    /// <summary>
    /// User’s first address line. This query parameter is only used (optionally) for identity_match package requests.
    /// </summary>
    public string? AddressLine1 { get; init; }

    /// <summary>
    /// User’s second address line. This query parameter is only used (optionally) for identity_match package requests.
    /// </summary>
    public string? AddressLine2 { get; init; }

    /// <summary>
    /// User’s city. This query parameter is only used (optionally) for identity_match package requests.
    /// </summary>
    public string? City { get; init; }

    /// <summary>
    /// User’s country subdivision, such as state, province, or locality. This query parameter is only used (optionally) for identity_match package requests.
    /// </summary>
    public string? State { get; init; }

    /// <summary>
    /// User’s postal zip code. This query parameter is only used (optionally) for identity_match package requests.
    /// </summary>
    public string? PostalCode { get; init; }

    /// <summary>
    /// User’s country, up to two characters. This query parameter is only used (optionally) for identity_match package requests.
    /// </summary>
    public string? AddressCountryCode { get; init; }

    /// <summary>
    /// User’s national ID, such as SSN or Passport ID. This query parameter is only used (optionally) for identity_match package requests.
    /// </summary>
    public string? NationalId { get; init; }

    /// <summary>
    /// User’s date of birth, in YYYYMMDD format. This query parameter is only used (optionally) for identity_match package requests.
    /// </summary>
    public string? DateOfBirth { get; init; }

    /// <summary>
    /// The date you obtained consent to call or text the end-user of the phone number or a date on which you are reasonably certain that the end-user could still be reached at that number. This query parameter is only used (optionally) for reassigned_number package requests.
    /// </summary>
    public string? LastVerifiedDate { get; init; }

    /// <summary>
    /// The unique identifier associated with a verification process through verify API. This query parameter is only used (optionally) for pre_fill package requests.
    /// </summary>
    public string? VerificationSid { get; init; }

    /// <summary>
    /// The optional partnerSubId parameter to provide context for your sub-accounts, tenantIDs, sender IDs or other segmentation, enhancing the accuracy of the risk analysis.
    /// </summary>
    public string? PartnerSubId { get; init; }
}
