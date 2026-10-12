using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ProxyV1PhoneNumber;

/// <summary>
/// The inputs of the CreatePhoneNumber2 operation.
/// </summary>
public sealed record CreatePhoneNumber2Request
{
    /// <summary>
    /// The SID parent <see href="https://www.twilio.com/docs/proxy/api/service">Service</see> resource of the new PhoneNumber resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KS[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of a Twilio <see href="https://www.twilio.com/docs/phone-numbers/api/incomingphonenumber-resource">IncomingPhoneNumber</see> resource that represents the Twilio Number you would like to assign to your Proxy Service.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^PN[0-9a-fA-F]{32}$")]
    public string? Sid { get; init; }

    /// <summary>
    /// The phone number in <see href="https://www.twilio.com/docs/glossary/what-e164">E.164</see> format.  E.164 phone numbers consist of a + followed by the country code and subscriber number without punctuation characters. For example, +14155551234.
    /// </summary>
    public string? PhoneNumber { get; init; }

    /// <summary>
    /// Whether the new phone number should be reserved and not be assigned to a participant using proxy pool logic. See <see href="https://www.twilio.com/docs/proxy/reserved-phone-numbers">Reserved Phone Numbers</see> for more information.
    /// </summary>
    public bool? IsReserved { get; init; }
}
