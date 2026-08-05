using System.Text.Json.Serialization;
using Twilio.Core.Enum;

namespace Twilio.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ConversationMessageEnumOrderType>))]
public sealed record ConversationMessageEnumOrderType : StringEnum<ConversationMessageEnumOrderType>
{
    private ConversationMessageEnumOrderType(string value) : base(value)
    {
    }

    public static readonly ConversationMessageEnumOrderType Asc = new("asc");

    public static readonly ConversationMessageEnumOrderType Desc = new("desc");

    public static ConversationMessageEnumOrderType FromValue(string value) => FromValueCore(value);
}
