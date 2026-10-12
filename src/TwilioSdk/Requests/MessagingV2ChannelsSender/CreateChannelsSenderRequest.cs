using TwilioSdk.Models;

namespace TwilioSdk.Requests.MessagingV2ChannelsSender;

/// <summary>
/// The inputs of the CreateChannelsSender operation.
/// </summary>
public sealed record CreateChannelsSenderRequest
{
    public required MessagingV2ChannelsSenderRequestsCreate Body { get; init; }
}
