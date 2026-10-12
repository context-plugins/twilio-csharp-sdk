using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1AlphaSender;

/// <summary>
/// The inputs of the CreateAlphaSender operation.
/// </summary>
public sealed record CreateAlphaSenderRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/chat/rest/service-resource">Service</see> to create the resource under.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The Alphanumeric Sender ID string. Can be up to 11 characters long. Valid characters are A-Z, a-z, 0-9, space, hyphen <c>-</c>, plus <c>+</c>, underscore <c>_</c> and ampersand <c>&amp;</c>. This value cannot contain only numbers.
    /// </summary>
    public required string AlphaSender { get; init; }
}
