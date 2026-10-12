using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ProxyV1PhoneNumber;

/// <summary>
/// The inputs of the UpdatePhoneNumber operation.
/// </summary>
public sealed record UpdatePhoneNumberRequest
{
    /// <summary>
    /// The SID of the parent <see href="https://www.twilio.com/docs/proxy/api/service">Service</see> of the PhoneNumber resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KS[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the PhoneNumber resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^PN[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// Whether the phone number should be reserved and not be assigned to a participant using proxy pool logic. See <see href="https://www.twilio.com/docs/proxy/reserved-phone-numbers">Reserved Phone Numbers</see> for more information.
    /// </summary>
    public bool? IsReserved { get; init; }
}
