using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ProxyV1Participant;

/// <summary>
/// The inputs of the CreateParticipant2 operation.
/// </summary>
public sealed record CreateParticipant2Request
{
    /// <summary>
    /// The SID of the parent <see href="https://www.twilio.com/docs/proxy/api/service">Service</see> resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KS[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the parent <see href="https://www.twilio.com/docs/proxy/api/session">Session</see> resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KC[0-9a-fA-F]{32}$")]
    public required string SessionSid { get; init; }

    /// <summary>
    /// The phone number of the Participant.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The string that you assigned to describe the participant. This value must be 255 characters or fewer. <b>This value should not have PII.</b>
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The proxy phone number to use for the Participant. If not specified, Proxy will select a number from the pool.
    /// </summary>
    public string? ProxyIdentifier { get; init; }

    /// <summary>
    /// The SID of the Proxy Identifier to assign to the Participant.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^PN[0-9a-fA-F]{32}$")]
    public string? ProxyIdentifierSid { get; init; }
}
