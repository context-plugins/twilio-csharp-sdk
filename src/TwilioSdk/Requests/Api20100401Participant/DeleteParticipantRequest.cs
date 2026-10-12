using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Participant;

/// <summary>
/// The inputs of the DeleteParticipant operation.
/// </summary>
public sealed record DeleteParticipantRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Participant resources to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the conference with the participants to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CF[0-9a-fA-F]{32}$")]
    public required string ConferenceSid { get; init; }

    /// <summary>
    /// The <see href="https://www.twilio.com/docs/voice/api/call-resource">Call</see> SID or label of the participant to delete. Non URL safe characters in a label must be percent encoded, for example, a space character is represented as %20.
    /// </summary>
    public required string CallSid { get; init; }
}
