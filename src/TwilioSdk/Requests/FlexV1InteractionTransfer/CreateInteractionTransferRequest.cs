using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1InteractionTransfer;

/// <summary>
/// The inputs of the CreateInteractionTransfer operation.
/// </summary>
public sealed record CreateInteractionTransferRequest
{
    /// <summary>
    /// The Interaction Sid for the Interaction
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KD[0-9a-fA-F]{32}$")]
    public required string InteractionSid { get; init; }

    /// <summary>
    /// The Channel Sid for the Channel.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^UO[0-9a-fA-F]{32}$")]
    public required string ChannelSid { get; init; }

    public object? Body { get; init; }
}
