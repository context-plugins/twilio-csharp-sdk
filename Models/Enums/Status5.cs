using System.Text.Json.Serialization;
using Twilio.Core.Enum;

namespace Twilio.Models.Enums;

/// <summary>
/// The status of the country for the sender Id
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status5>))]
public sealed record Status5 : StringEnum<Status5>
{
    private Status5(string value) : base(value)
    {
    }

    public static readonly Status5 Live = new("LIVE");

    public static readonly Status5 NotLive = new("NOT_LIVE");

    public static Status5 FromValue(string value) => FromValueCore(value);
}
