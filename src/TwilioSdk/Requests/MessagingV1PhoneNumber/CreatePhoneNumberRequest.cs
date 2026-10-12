using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1PhoneNumber;

/// <summary>
/// The inputs of the CreatePhoneNumber operation.
/// </summary>
public sealed record CreatePhoneNumberRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/chat/rest/service-resource">Service</see> to create the resource under.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Phone Number being added to the Service.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^PN[0-9a-fA-F]{32}$")]
    public required string PhoneNumberSid { get; init; }
}
