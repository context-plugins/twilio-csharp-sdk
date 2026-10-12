using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1ChannelSender;

/// <summary>
/// The inputs of the FetchChannelSender operation.
/// </summary>
public sealed record FetchChannelSenderRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/chat/rest/service-resource">Service</see> to fetch the resource from.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public required string MessagingServiceSid { get; init; }

    /// <summary>
    /// The SID of the ChannelSender resource to fetch.
    /// </summary>
    public required string Sid { get; init; }
}
