using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.FlexV1InteractionChannelInvite;

/// <summary>
/// The inputs of the ListInteractionChannelInvite operation.
/// </summary>
public sealed record ListInteractionChannelInviteRequest
{
    /// <summary>
    /// The Interaction SID for this Channel.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KD[0-9a-fA-F]{32}$")]
    public required string InteractionSid { get; init; }

    /// <summary>
    /// The Channel SID for this Participant.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^UO[0-9a-fA-F]{32}$")]
    public required string ChannelSid { get; init; }

    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 1000.
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public long? PageSize { get; init; }

    /// <summary>
    /// The page index. This value is simply for client state.
    /// </summary>
    [Minimum(0)]
    public int? Page { get; init; }

    /// <summary>
    /// The page token. This is provided by the API.
    /// </summary>
    public string? PageToken { get; init; }
}
