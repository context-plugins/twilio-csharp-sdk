using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.FlexV1InteractionChannelParticipant;

/// <summary>
/// The inputs of the CreateInteractionChannelParticipant operation.
/// </summary>
public sealed record CreateInteractionChannelParticipantRequest
{
    /// <summary>
    /// The Interaction Sid for the new Channel Participant.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KD[0-9a-fA-F]{32}$")]
    public required string InteractionSid { get; init; }

    /// <summary>
    /// The Channel Sid for the new Channel Participant.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^UO[0-9a-fA-F]{32}$")]
    public required string ChannelSid { get; init; }

    /// <summary>
    /// Participant type. Can be: <c>agent</c>, <c>customer</c>, <c>supervisor</c>, <c>external</c>, <c>unknown</c>
    /// </summary>
    public required InteractionChannelParticipantEnumType Type { get; init; }

    /// <summary>
    /// JSON representing the Media Properties for the new Participant.
    /// </summary>
    public required object MediaProperties { get; init; }

    /// <summary>
    /// Object representing the Routing Properties for the new Participant.
    /// </summary>
    public object? RoutingProperties { get; init; }
}
