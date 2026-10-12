using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.FlexV1InteractionChannel;

/// <summary>
/// The inputs of the UpdateInteractionChannel operation.
/// </summary>
public sealed record UpdateInteractionChannelRequest
{
    /// <summary>
    /// The unique string created by Twilio to identify an Interaction resource, prefixed with KD.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KD[0-9a-fA-F]{32}$")]
    public required string InteractionSid { get; init; }

    /// <summary>
    /// The unique string created by Twilio to identify an Interaction Channel resource, prefixed with UO.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^UO[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    public required InteractionChannelEnumUpdateChannelStatus Status { get; init; }

    /// <summary>
    /// It changes the state of associated tasks. Routing status is required, When the channel status is set to <c>inactive</c>. Allowed Value for routing status is <c>closed</c>. Otherwise Optional, if not specified, all tasks will be set to <c>wrapping</c>.
    /// </summary>
    public object? Routing { get; init; }
}
