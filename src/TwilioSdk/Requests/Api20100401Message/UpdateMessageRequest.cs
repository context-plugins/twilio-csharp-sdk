using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Message;

/// <summary>
/// The inputs of the UpdateMessage operation.
/// </summary>
public sealed record UpdateMessageRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Message resources to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the Message resource to be updated
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^(SM|MM)[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The new <c>body</c> of the Message resource. To redact the text content of a Message, this parameter's value must be an empty string
    /// </summary>
    public string? Body { get; init; }

    public MessageEnumUpdateStatus? Status { get; init; }
}
