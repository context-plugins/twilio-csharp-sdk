using System.Text.Json.Serialization;
using Twilio.Core.Enum;

namespace Twilio.Models.Enums;

/// <summary>
/// Current status of the operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status2>))]
public sealed record Status2 : StringEnum<Status2>
{
    private Status2(string value) : base(value)
    {
    }

    public static readonly Status2 Pending = new("PENDING");

    public static readonly Status2 Running = new("RUNNING");

    public static readonly Status2 Cancelled = new("CANCELLED");

    public static readonly Status2 Completed = new("COMPLETED");

    public static readonly Status2 Failed = new("FAILED");

    public static Status2 FromValue(string value) => FromValueCore(value);
}
