using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1WebChannelApi;

/// <summary>
/// The inputs of the CreateWebChannel operation.
/// </summary>
public sealed record CreateWebChannelRequest
{
    /// <summary>
    /// The SID of the Flex Flow.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FO[0-9a-fA-F]{32}$")]
    public required string FlexFlowSid { get; init; }

    /// <summary>
    /// The chat identity.
    /// </summary>
    public required string Identity { get; init; }

    /// <summary>
    /// The chat participant's friendly name.
    /// </summary>
    public required string CustomerFriendlyName { get; init; }

    /// <summary>
    /// The chat channel's friendly name.
    /// </summary>
    public required string ChatFriendlyName { get; init; }

    /// <summary>
    /// The chat channel's unique name.
    /// </summary>
    public string? ChatUniqueName { get; init; }

    /// <summary>
    /// The pre-engagement data.
    /// </summary>
    public string? PreEngagementData { get; init; }
}
