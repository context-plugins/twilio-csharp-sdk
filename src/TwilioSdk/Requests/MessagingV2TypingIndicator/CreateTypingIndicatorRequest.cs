using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.MessagingV2TypingIndicator;

/// <summary>
/// The inputs of the CreateTypingIndicator operation.
/// </summary>
public sealed record CreateTypingIndicatorRequest
{
    /// <summary>
    /// Shared channel identifier
    /// </summary>
    public required Channel Channel { get; init; }

    /// <summary>
    /// Message SID that identifies the conversation thread for the typing indicator. Must be a valid Twilio Message SID (SM*) or Media SID (MM*) from an existing WhatsApp conversation.
    /// </summary>
    [RegularExpression("^(SM|MM)[0-9a-fA-F]{32}$")]
    public required string MessageId { get; init; }
}
