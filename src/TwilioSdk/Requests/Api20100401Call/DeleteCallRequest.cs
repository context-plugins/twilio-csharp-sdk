using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Call;

/// <summary>
/// The inputs of the DeleteCall operation.
/// </summary>
public sealed record DeleteCallRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Call resource(s) to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The Twilio-provided Call SID that uniquely identifies the Call resource to delete
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
