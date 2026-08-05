using System.Text.Json.Serialization;
using Twilio.Core.Enum;

namespace Twilio.Models.Enums;

/// <summary>
/// The channel for Communication.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Channel>))]
public sealed record Channel : StringEnum<Channel>
{
    private Channel(string value) : base(value)
    {
    }

    public static readonly Channel Voice = new("VOICE");

    public static readonly Channel Sms = new("SMS");

    public static readonly Channel Rcs = new("RCS");

    public static readonly Channel Whatsapp = new("WHATSAPP");

    public static readonly Channel Chat = new("CHAT");

    public static Channel FromValue(string value) => FromValueCore(value);
}
