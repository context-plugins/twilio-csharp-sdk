using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Queue;

/// <summary>
/// The inputs of the UpdateQueue operation.
/// </summary>
public sealed record UpdateQueueRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Queue resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Queue resource to update
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^QU[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// A descriptive string that you created to describe this resource. It can be up to 64 characters long.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The maximum number of calls allowed to be in the queue. The default is 1000. The maximum is 5000.
    /// </summary>
    public int? MaxSize { get; init; }
}
