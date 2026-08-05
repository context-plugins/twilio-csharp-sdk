using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Twilio.Core.Models;

namespace Twilio.Models.OneOf;

/// <summary>
/// Request body for sending a typing indicator. The schema varies by channel. Use the <c>channel</c> field to determine which properties are required.
/// </summary>
[JsonConverter(typeof(TypingIndicatorRequestConverter))]
public record TypingIndicatorRequest
{
    private readonly Optional<WhatsAppTypingIndicatorRequest> _whatsAppTypingIndicatorRequestValue;

    private readonly Optional<AppleTypingIndicatorRequest> _appleTypingIndicatorRequestValue;

    private TypingIndicatorRequest(Optional<WhatsAppTypingIndicatorRequest> whatsAppTypingIndicatorRequestValue,
        Optional<AppleTypingIndicatorRequest> appleTypingIndicatorRequestValue)
    {
        _whatsAppTypingIndicatorRequestValue = whatsAppTypingIndicatorRequestValue;
        _appleTypingIndicatorRequestValue = appleTypingIndicatorRequestValue;
    }

    public static TypingIndicatorRequest WhatsAppTypingIndicatorRequest(WhatsAppTypingIndicatorRequest value) =>
        new(Optional<WhatsAppTypingIndicatorRequest>.Some(value), default);

    public static TypingIndicatorRequest AppleTypingIndicatorRequest(AppleTypingIndicatorRequest value) =>
        new(default, Optional<AppleTypingIndicatorRequest>.Some(value));

    public bool TryGetWhatsAppTypingIndicatorRequest(out WhatsAppTypingIndicatorRequest value) =>
        _whatsAppTypingIndicatorRequestValue.TryGetValue(out value);

    public bool TryGetAppleTypingIndicatorRequest(out AppleTypingIndicatorRequest value) =>
        _appleTypingIndicatorRequestValue.TryGetValue(out value);

    public static implicit operator TypingIndicatorRequest(WhatsAppTypingIndicatorRequest value) =>
        WhatsAppTypingIndicatorRequest(value);

    public static implicit operator TypingIndicatorRequest(AppleTypingIndicatorRequest value) =>
        AppleTypingIndicatorRequest(value);
}

file sealed class TypingIndicatorRequestConverter : JsonConverter<TypingIndicatorRequest>
{
    public override TypingIndicatorRequest Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (!root.TryGetProperty("channel", out var typeProperty))
        {
            throw new JsonException("Missing required 'channel' discriminator field");
        }
        var discriminator = typeProperty.GetString();
        return discriminator switch
        {
            "WHATSAPP" => TypingIndicatorRequest.WhatsAppTypingIndicatorRequest(root.Deserialize<WhatsAppTypingIndicatorRequest>(options)!),
            "APPLE" => TypingIndicatorRequest.AppleTypingIndicatorRequest(root.Deserialize<AppleTypingIndicatorRequest>(options)!),
            _ => throw new JsonException($"JSON does not match WhatsAppTypingIndicatorRequest or AppleTypingIndicatorRequest schemas: {root.ToString()}")
        };
    }

    public override void Write(Utf8JsonWriter writer, TypingIndicatorRequest value, JsonSerializerOptions options)
    {
        if (value.TryGetWhatsAppTypingIndicatorRequest(out var whatsAppTypingIndicatorRequestValue))
        {
            JsonSerializer.Serialize(writer, whatsAppTypingIndicatorRequestValue, options);
        }
        else if (value.TryGetAppleTypingIndicatorRequest(out var appleTypingIndicatorRequestValue))
        {
            JsonSerializer.Serialize(writer, appleTypingIndicatorRequestValue, options);
        }
        else
        {
            throw new JsonException($"{nameof(TypingIndicatorRequest)} contains no valid value to serialize.");
        }
    }
}
