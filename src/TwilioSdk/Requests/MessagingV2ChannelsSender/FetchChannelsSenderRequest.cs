using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV2ChannelsSender;

/// <summary>
/// The inputs of the FetchChannelsSender operation.
/// </summary>
public sealed record FetchChannelsSenderRequest
{
    /// <summary>
    /// The SID of the sender.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^XE[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
