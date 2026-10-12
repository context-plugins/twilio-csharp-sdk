using System.Collections.Generic;

namespace TwilioSdk.Requests.LookupsV1PhoneNumberApi;

/// <summary>
/// The inputs of the FetchPhoneNumber2 operation.
/// </summary>
public sealed record FetchPhoneNumber2Request
{
    /// <summary>
    /// The phone number to lookup in <see href="https://www.twilio.com/docs/glossary/what-e164">E.164</see> format, which consists of a + followed by the country code and subscriber number.
    /// </summary>
    public required string PhoneNumber { get; init; }

    /// <summary>
    /// The <see href="https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2">ISO country code</see> of the phone number to fetch. This is used to specify the country when the phone number is provided in a national format.
    /// </summary>
    public string? CountryCode { get; init; }

    /// <summary>
    /// The type of information to return. Can be: <c>carrier</c> or <c>caller-name</c>. The default is null. To retrieve both types of information, specify this parameter twice; once with <c>carrier</c> and once with <c>caller-name</c> as the value.
    /// </summary>
    public IReadOnlyList<string>? Type { get; init; }

    /// <summary>
    /// The <c>unique_name</c> of an Add-on you would like to invoke. Can be the <c>unique_name</c> of an Add-on that is installed on your account. You can specify multiple instances of this parameter to invoke multiple Add-ons. For more information about  Add-ons, see the <see href="https://www.twilio.com/docs/add-ons">Add-ons documentation</see>.
    /// </summary>
    public IReadOnlyList<string>? AddOns { get; init; }

    /// <summary>
    /// Data specific to the add-on you would like to invoke. The content and format of this value depends on the add-on.
    /// </summary>
    public object? AddOnsData { get; init; }
}
