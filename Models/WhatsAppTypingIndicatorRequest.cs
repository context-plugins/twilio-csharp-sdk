using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Twilio.Models.Enums;

namespace Twilio.Models;

/// <summary>
/// Typing indicator request for WhatsApp channel. Requires a messageId from a recent inbound message.
/// </summary>
public record WhatsAppTypingIndicatorRequest
{
    /// <summary>
    /// The messaging channel. Must be "WHATSAPP".
    /// </summary>
    [JsonPropertyName("channel")]
    public required Channel8 Channel { get; init; }

    /// <summary>
    /// The SID of a recent inbound message from the recipient. Must be an SM or MM SID format.
    /// </summary>
    [JsonPropertyName("messageId")]
    [RegularExpression("^(SM|MM)[0-9a-fA-F]{32}$")]
    public required string MessageId { get; init; }
}
