using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401OutgoingCallerId;

/// <summary>
/// The inputs of the DeleteOutgoingCallerId operation.
/// </summary>
public sealed record DeleteOutgoingCallerIdRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the OutgoingCallerId resources to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the OutgoingCallerId resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^PN[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
