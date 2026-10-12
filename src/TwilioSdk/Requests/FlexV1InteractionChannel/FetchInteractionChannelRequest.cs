using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1InteractionChannel;

/// <summary>
/// The inputs of the FetchInteractionChannel operation.
/// </summary>
public sealed record FetchInteractionChannelRequest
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
}
