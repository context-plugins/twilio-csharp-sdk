using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models;

namespace TwilioSdk.Requests.MessagingV2ChannelsSender;

/// <summary>
/// The inputs of the UpdateChannelsSender operation.
/// </summary>
public sealed record UpdateChannelsSenderRequest
{
    /// <summary>
    /// The SID of the sender.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^XE[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    public MessagingV2ChannelsSenderRequestsUpdate? Body { get; init; }
}
