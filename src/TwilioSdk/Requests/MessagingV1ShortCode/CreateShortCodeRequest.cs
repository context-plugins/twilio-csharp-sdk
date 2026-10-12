using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1ShortCode;

/// <summary>
/// The inputs of the CreateShortCode operation.
/// </summary>
public sealed record CreateShortCodeRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/chat/rest/service-resource">Service</see> to create the resource under.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the ShortCode resource being added to the Service.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^SC[0-9a-fA-F]{32}$")]
    public required string ShortCodeSid { get; init; }
}
