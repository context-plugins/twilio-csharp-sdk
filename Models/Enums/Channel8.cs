using System.Text.Json.Serialization;
using Twilio.Core.Enum;

namespace Twilio.Models.Enums;

/// <summary>
/// The messaging channel. Must be "WHATSAPP".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Channel8>))]
public sealed record Channel8 : StringEnum<Channel8>
{
    private Channel8(string value) : base(value)
    {
    }

    public static readonly Channel8 Whatsapp = new("WHATSAPP");

    public static Channel8 FromValue(string value) => FromValueCore(value);
}
