using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Models;

namespace TwilioSdk.Models.OneOf;

[JsonConverter(typeof(V2ConversationsActionsRequestConverter))]
public record V2ConversationsActionsRequest
{
    private V2ConversationsActionsRequest()
    {
    }
}

file sealed class V2ConversationsActionsRequestConverter : JsonConverter<V2ConversationsActionsRequest>
{
    public override V2ConversationsActionsRequest Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (!root.TryGetProperty("type", out var typeProperty))
        {
            throw new JsonException("Missing required 'type' discriminator field");
        }
        var discriminator = typeProperty.GetString();
        return discriminator switch
        {
            _ => throw new JsonException($"JSON does not match  schemas: {root.ToString()}")
        };
    }

    public override void Write(Utf8JsonWriter writer,
        V2ConversationsActionsRequest value,
        JsonSerializerOptions options)
    {
        throw new JsonException($"{nameof(V2ConversationsActionsRequest)} contains no valid value to serialize.");
    }
}
