using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1ChannelSender;

/// <summary>
/// The inputs of the CreateChannelSender operation.
/// </summary>
public sealed record CreateChannelSenderRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/chat/rest/service-resource">Service</see> to create the resource under.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public required string MessagingServiceSid { get; init; }

    /// <summary>
    /// The SID of the Channel Sender being added to the Service.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^XE[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
