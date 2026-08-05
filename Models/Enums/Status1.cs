using System.Text.Json.Serialization;
using Twilio.Core.Enum;

namespace Twilio.Models.Enums;

/// <summary>
/// Current status of the Action.
/// - PENDING: Action accepted, awaiting downstream confirmation
/// - COMPLETED: Downstream backend confirmed the action
/// - FAILED: Downstream backend reported a failure
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status1>))]
public sealed record Status1 : StringEnum<Status1>
{
    private Status1(string value) : base(value)
    {
    }

    public static readonly Status1 Pending = new("PENDING");

    public static readonly Status1 Completed = new("COMPLETED");

    public static readonly Status1 Failed = new("FAILED");

    public static Status1 FromValue(string value) => FromValueCore(value);
}
