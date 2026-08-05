using System.Text.Json.Serialization;
using Twilio.Core.Enum;

namespace Twilio.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ServiceConversationMessageEnumOrderType>))]
public sealed record ServiceConversationMessageEnumOrderType : StringEnum<ServiceConversationMessageEnumOrderType>
{
    private ServiceConversationMessageEnumOrderType(string value) : base(value)
    {
    }

    public static readonly ServiceConversationMessageEnumOrderType Asc = new("asc");

    public static readonly ServiceConversationMessageEnumOrderType Desc = new("desc");

    public static ServiceConversationMessageEnumOrderType FromValue(string value) => FromValueCore(value);
}
