using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.FlexV1ChannelApi;

/// <summary>
/// The inputs of the CreateChannel operation.
/// </summary>
public sealed record CreateChannelRequest
{
    /// <summary>
    /// The SID of the Flex Flow.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FO[0-9a-fA-F]{32}$")]
    public required string FlexFlowSid { get; init; }

    /// <summary>
    /// The <c>identity</c> value that uniquely identifies the new resource's chat User.
    /// </summary>
    public required string Identity { get; init; }

    /// <summary>
    /// The chat participant's friendly name.
    /// </summary>
    public required string ChatUserFriendlyName { get; init; }

    /// <summary>
    /// The chat channel's friendly name.
    /// </summary>
    public required string ChatFriendlyName { get; init; }

    /// <summary>
    /// The Target Contact Identity, for example the phone number of an SMS.
    /// </summary>
    public string? Target { get; init; }

    /// <summary>
    /// The chat channel's unique name.
    /// </summary>
    public string? ChatUniqueName { get; init; }

    /// <summary>
    /// The pre-engagement data.
    /// </summary>
    public string? PreEngagementData { get; init; }

    /// <summary>
    /// The SID of the TaskRouter Task. Only valid when integration type is <c>task</c>. <c>null</c> for integration types <c>studio</c> &amp; <c>external</c>
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WT[0-9a-fA-F]{32}$")]
    public string? TaskSid { get; init; }

    /// <summary>
    /// The Task attributes to be added for the TaskRouter Task.
    /// </summary>
    public string? TaskAttributes { get; init; }

    /// <summary>
    /// Whether to create the channel as long-lived.
    /// </summary>
    public bool? LongLived { get; init; }
}
