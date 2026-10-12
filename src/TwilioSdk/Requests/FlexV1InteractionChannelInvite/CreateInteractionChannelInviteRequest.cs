using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1InteractionChannelInvite;

/// <summary>
/// The inputs of the CreateInteractionChannelInvite operation.
/// </summary>
public sealed record CreateInteractionChannelInviteRequest
{
    /// <summary>
    /// The Interaction SID for this Channel.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KD[0-9a-fA-F]{32}$")]
    public required string InteractionSid { get; init; }

    /// <summary>
    /// The Channel SID for this Invite.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^UO[0-9a-fA-F]{32}$")]
    public required string ChannelSid { get; init; }

    /// <summary>
    /// The Interaction's routing logic.
    /// </summary>
    public required object Routing { get; init; }
}
