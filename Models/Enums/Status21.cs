using System.Text.Json.Serialization;
using Twilio.Core.Enum;

namespace Twilio.Models.Enums;

/// <summary>
/// Status of the Sender ID Registration Application
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status21>))]
public sealed record Status21 : StringEnum<Status21>
{
    private Status21(string value) : base(value)
    {
    }

    public static readonly Status21 Draft = new("DRAFT");

    public static readonly Status21 PendingReview = new("PENDING_REVIEW");

    public static readonly Status21 InReview = new("IN_REVIEW");

    public static readonly Status21 TwilioApproved = new("TWILIO_APPROVED");

    public static readonly Status21 TwilioRejected = new("TWILIO_REJECTED");

    public static Status21 FromValue(string value) => FromValueCore(value);
}
