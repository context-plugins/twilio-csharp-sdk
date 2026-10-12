using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ProxyV1PhoneNumber;

/// <summary>
/// The inputs of the DeletePhoneNumber2 operation.
/// </summary>
public sealed record DeletePhoneNumber2Request
{
    /// <summary>
    /// The SID of the parent <see href="https://www.twilio.com/docs/proxy/api/service">Service</see> of the PhoneNumber resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KS[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the PhoneNumber resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^PN[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
