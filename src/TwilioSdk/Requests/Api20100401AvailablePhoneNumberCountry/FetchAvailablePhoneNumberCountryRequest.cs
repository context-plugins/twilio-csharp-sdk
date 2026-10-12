using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401AvailablePhoneNumberCountry;

/// <summary>
/// The inputs of the FetchAvailablePhoneNumberCountry operation.
/// </summary>
public sealed record FetchAvailablePhoneNumberCountryRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> requesting the available phone number Country resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The <see href="https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2">ISO-3166-1</see> country code of the country to fetch available phone number information about.
    /// </summary>
    public required string CountryCode { get; init; }
}
