using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401MediaInstance;

/// <summary>
/// The inputs of the DeleteMedia operation.
/// </summary>
public sealed record DeleteMediaRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that is associated with the Media resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the Message resource that is associated with the Media resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^(SM|MM)[0-9a-fA-F]{32}$")]
    public required string MessageSid { get; init; }

    /// <summary>
    /// The unique identifier of the to-be-deleted Media resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^ME[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
