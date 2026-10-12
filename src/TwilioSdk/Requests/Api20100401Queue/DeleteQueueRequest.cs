using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Queue;

/// <summary>
/// The inputs of the DeleteQueue operation.
/// </summary>
public sealed record DeleteQueueRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Queue resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Queue resource to delete
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^QU[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
