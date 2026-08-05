using System.Text.Json.Serialization;
using Twilio.Core.Enum;

namespace Twilio.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status11>))]
public sealed record Status11 : StringEnum<Status11>
{
    private Status11(string value) : base(value)
    {
    }

    public static readonly Status11 Live = new("LIVE");

    public static readonly Status11 NotLive = new("NOT_LIVE");

    public static Status11 FromValue(string value) => FromValueCore(value);
}
