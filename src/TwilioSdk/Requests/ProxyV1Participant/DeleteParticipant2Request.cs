using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ProxyV1Participant;

/// <summary>
/// The inputs of the DeleteParticipant2 operation.
/// </summary>
public sealed record DeleteParticipant2Request
{
    /// <summary>
    /// The SID of the parent <see href="https://www.twilio.com/docs/proxy/api/service">Service</see> of the resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KS[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the parent <see href="https://www.twilio.com/docs/proxy/api/session">Session</see> of the resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KC[0-9a-fA-F]{32}$")]
    public required string SessionSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Participant resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KP[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
