using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1InteractionTransfer;

/// <summary>
/// The inputs of the FetchInteractionTransfer operation.
/// </summary>
public sealed record FetchInteractionTransferRequest
{
    /// <summary>
    /// The Interaction Sid for this channel.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KD[0-9a-fA-F]{32}$")]
    public required string InteractionSid { get; init; }

    /// <summary>
    /// The Channel Sid for this Transfer.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^UO[0-9a-fA-F]{32}$")]
    public required string ChannelSid { get; init; }

    /// <summary>
    /// The unique string created by Twilio to identify a Transfer resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^UX[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
