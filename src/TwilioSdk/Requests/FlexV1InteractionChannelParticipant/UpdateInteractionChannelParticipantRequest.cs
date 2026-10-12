using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.FlexV1InteractionChannelParticipant;

/// <summary>
/// The inputs of the UpdateInteractionChannelParticipant operation.
/// </summary>
public sealed record UpdateInteractionChannelParticipantRequest
{
    /// <summary>
    /// The Interaction Sid for this channel.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KD[0-9a-fA-F]{32}$")]
    public required string InteractionSid { get; init; }

    /// <summary>
    /// The Channel Sid for this Participant.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^UO[0-9a-fA-F]{32}$")]
    public required string ChannelSid { get; init; }

    /// <summary>
    /// The unique string created by Twilio to identify an Interaction Channel resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^UT[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    public required InteractionChannelParticipantEnumStatus Status { get; init; }
}
