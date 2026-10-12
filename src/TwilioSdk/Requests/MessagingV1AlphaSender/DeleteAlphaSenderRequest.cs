using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1AlphaSender;

/// <summary>
/// The inputs of the DeleteAlphaSender operation.
/// </summary>
public sealed record DeleteAlphaSenderRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/chat/rest/service-resource">Service</see> to delete the resource from.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the AlphaSender resource to delete.
    /// </summary>
    public required string Sid { get; init; }
}
