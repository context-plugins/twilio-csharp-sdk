using System.Text.Json.Serialization;
using Twilio.Core.Enum;

namespace Twilio.Models.Enums;

/// <summary>
/// Sort order direction, ascending or descending
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Direction>))]
public sealed record Direction : StringEnum<Direction>
{
    private Direction(string value) : base(value)
    {
    }

    public static readonly Direction Asc = new("ASC");

    public static readonly Direction Desc = new("DESC");

    public static Direction FromValue(string value) => FromValueCore(value);
}
