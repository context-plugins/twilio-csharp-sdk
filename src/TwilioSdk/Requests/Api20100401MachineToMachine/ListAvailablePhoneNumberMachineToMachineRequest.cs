using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.Api20100401MachineToMachine;

/// <summary>
/// The inputs of the ListAvailablePhoneNumberMachineToMachine operation.
/// </summary>
public sealed record ListAvailablePhoneNumberMachineToMachineRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> requesting the AvailablePhoneNumber resources.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The <see href="https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2">ISO-3166-1</see> country code of the country from which to read phone numbers.
    /// </summary>
    public required string CountryCode { get; init; }

    /// <summary>
    /// The area code of the phone numbers to read. Applies to only phone numbers in the US and Canada.
    /// </summary>
    public int? AreaCode { get; init; }

    /// <summary>
    /// Matching pattern to identify phone numbers. This pattern can be between 2 and 16 characters long and allows all digits (0-9) and all non-diacritic latin alphabet letters (a-z, A-Z). It accepts four meta-characters: <c>*</c>, <c>%</c>, <c>+</c>, <c>$</c>. The <c>*</c> and <c>%</c> meta-characters can appear multiple times in the pattern. To match wildcards at the beginning or end of the pattern, use <c>*</c> to match any single character or <c>%</c> to match a sequence of characters. If you use the wildcard patterns, it must include at least two non-meta-characters, and wildcards cannot be used between non-meta-characters. To match the beginning of a pattern, start the pattern with <c>+</c>. To match the end of the pattern, append the pattern with <c>$</c>. These meta-characters can't be adjacent to each other.
    /// </summary>
    public string? Contains { get; init; }

    /// <summary>
    /// Whether the phone numbers can receive text messages. Can be: <c>true</c> or <c>false</c>.
    /// </summary>
    public bool? SmsEnabled { get; init; }

    /// <summary>
    /// Whether the phone numbers can receive MMS messages. Can be: <c>true</c> or <c>false</c>.
    /// </summary>
    public bool? MmsEnabled { get; init; }

    /// <summary>
    /// Whether the phone numbers can receive calls. Can be: <c>true</c> or <c>false</c>.
    /// </summary>
    public bool? VoiceEnabled { get; init; }

    /// <summary>
    /// Whether to exclude phone numbers that require an <see href="https://www.twilio.com/docs/usage/api/address">Address</see>. Can be: <c>true</c> or <c>false</c> and the default is <c>false</c>.
    /// </summary>
    public bool? ExcludeAllAddressRequired { get; init; }

    /// <summary>
    /// Whether to exclude phone numbers that require a local <see href="https://www.twilio.com/docs/usage/api/address">Address</see>. Can be: <c>true</c> or <c>false</c> and the default is <c>false</c>.
    /// </summary>
    public bool? ExcludeLocalAddressRequired { get; init; }

    /// <summary>
    /// Whether to exclude phone numbers that require a foreign <see href="https://www.twilio.com/docs/usage/api/address">Address</see>. Can be: <c>true</c> or <c>false</c> and the default is <c>false</c>.
    /// </summary>
    public bool? ExcludeForeignAddressRequired { get; init; }

    /// <summary>
    /// Whether to read phone numbers that are new to the Twilio platform. Can be: <c>true</c> or <c>false</c> and the default is <c>true</c>.
    /// </summary>
    public bool? Beta { get; init; }

    /// <summary>
    /// Given a phone number, find a geographically close number within <c>distance</c> miles. Distance defaults to 25 miles. Applies to only phone numbers in the US and Canada.
    /// </summary>
    public string? NearNumber { get; init; }

    /// <summary>
    /// Given a latitude/longitude pair <c>lat,long</c> find geographically close numbers within <c>distance</c> miles. Applies to only phone numbers in the US and Canada.
    /// </summary>
    public string? NearLatLong { get; init; }

    /// <summary>
    /// The search radius, in miles, for a <c>near_</c> query.  Can be up to <c>500</c> and the default is <c>25</c>. Applies to only phone numbers in the US and Canada.
    /// </summary>
    public int? Distance { get; init; }

    /// <summary>
    /// Limit results to a particular postal code. Given a phone number, search within the same postal code as that number. Applies to only phone numbers in the US and Canada.
    /// </summary>
    public string? InPostalCode { get; init; }

    /// <summary>
    /// Limit results to a particular region, state, or province. Given a phone number, search within the same region as that number. Applies to only phone numbers in the US and Canada.
    /// </summary>
    public string? InRegion { get; init; }

    /// <summary>
    /// Limit results to a specific rate center, or given a phone number search within the same rate center as that number. Requires <c>in_lata</c> to be set as well. Applies to only phone numbers in the US and Canada.
    /// </summary>
    public string? InRateCenter { get; init; }

    /// <summary>
    /// Limit results to a specific local access and transport area (<see href="https://en.wikipedia.org/wiki/Local_access_and_transport_area">LATA</see>). Given a phone number, search within the same <see href="https://en.wikipedia.org/wiki/Local_access_and_transport_area">LATA</see> as that number. Applies to only phone numbers in the US and Canada.
    /// </summary>
    public string? InLata { get; init; }

    /// <summary>
    /// Limit results to a particular locality or city. Given a phone number, search within the same Locality as that number.
    /// </summary>
    public string? InLocality { get; init; }

    /// <summary>
    /// Whether the phone numbers can receive faxes. Can be: <c>true</c> or <c>false</c>.
    /// </summary>
    public bool? FaxEnabled { get; init; }

    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 1000.
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public long? PageSize { get; init; }

    /// <summary>
    /// The page index. This value is simply for client state.
    /// </summary>
    [Minimum(0)]
    public int? Page { get; init; }

    /// <summary>
    /// The page token. This is provided by the API.
    /// </summary>
    public string? PageToken { get; init; }
}
