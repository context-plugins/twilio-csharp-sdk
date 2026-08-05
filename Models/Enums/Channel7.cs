using System.Text.Json.Serialization;
using Twilio.Core.Enum;

namespace Twilio.Models.Enums;

/// <summary>
/// Shared channel identifier
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Channel7>))]
public sealed record Channel7 : StringEnum<Channel7>
{
    private Channel7(string value) : base(value)
    {
    }

    public static readonly Channel7 Whatsapp = new("whatsapp");

    public static Channel7 FromValue(string value) => FromValueCore(value);
}
