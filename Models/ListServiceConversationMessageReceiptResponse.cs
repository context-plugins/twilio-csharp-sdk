using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Twilio.Models;

public record ListServiceConversationMessageReceiptResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("delivery_receipts")]
    public IReadOnlyList<ServiceConversationMessageReceipt>? DeliveryReceipts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta? Meta { get; init; }
}
