using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Participant;

/// <summary>
/// The inputs of the UpdateParticipant operation.
/// </summary>
public sealed record UpdateParticipantRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Participant resources to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the conference with the participant to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CF[0-9a-fA-F]{32}$")]
    public required string ConferenceSid { get; init; }

    /// <summary>
    /// The <see href="https://www.twilio.com/docs/voice/api/call-resource">Call</see> SID or label of the participant to update. Non URL safe characters in a label must be percent encoded, for example, a space character is represented as %20.
    /// </summary>
    public required string CallSid { get; init; }

    /// <summary>
    /// Whether the participant should be muted. Can be <c>true</c> or <c>false</c>. <c>true</c> will mute the participant, and <c>false</c> will un-mute them. Anything value other than <c>true</c> or <c>false</c> is interpreted as <c>false</c>.
    /// </summary>
    public bool? Muted { get; init; }

    /// <summary>
    /// Whether the participant should be on hold. Can be: <c>true</c> or <c>false</c>. <c>true</c> puts the participant on hold, and <c>false</c> lets them rejoin the conference.
    /// </summary>
    public bool? Hold { get; init; }

    /// <summary>
    /// The URL we call using the <c>hold_method</c> for music that plays when the participant is on hold. The URL may return an MP3 file, a WAV file, or a TwiML document that contains <c>&lt;Play&gt;</c>, <c>&lt;Say&gt;</c>, <c>&lt;Pause&gt;</c>, or <c>&lt;Redirect&gt;</c> verbs.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? HoldUrl { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>hold_url</c>. Can be: <c>GET</c> or <c>POST</c> and the default is <c>GET</c>.
    /// </summary>
    public HoldMethod? HoldMethod { get; init; }

    /// <summary>
    /// The URL we call using the <c>announce_method</c> for an announcement to the participant. The URL may return an MP3 file, a WAV file, or a TwiML document that contains <c>&lt;Play&gt;</c>, <c>&lt;Say&gt;</c>, <c>&lt;Pause&gt;</c>, or <c>&lt;Redirect&gt;</c> verbs.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? AnnounceUrl { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>announce_url</c>. Can be: <c>GET</c> or <c>POST</c> and defaults to <c>POST</c>.
    /// </summary>
    public AnnounceMethod1? AnnounceMethod { get; init; }

    /// <summary>
    /// The URL that Twilio calls using the <c>wait_method</c> before the conference has started. The URL may return an MP3 file, a WAV file, or a TwiML document. The default value is the URL of our standard hold music. If you do not want anything to play while waiting for the conference to start, specify an empty string by setting <c>wait_url</c> to <c>''</c>. For more details on the allowable verbs within the <c>waitUrl</c>, see the <c>waitUrl</c> attribute in the <see href="https://www.twilio.com/docs/voice/twiml/conference#attributes-waiturl">&lt;Conference&gt; TwiML instruction</see>.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? WaitUrl { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>wait_url</c>. Can be <c>GET</c> or <c>POST</c> and the default is <c>POST</c>. When using a static audio file, this should be <c>GET</c> so that we can cache the file.
    /// </summary>
    public WaitMethod? WaitMethod { get; init; }

    /// <summary>
    /// Whether to play a notification beep to the conference when the participant exits. Can be: <c>true</c> or <c>false</c>.
    /// </summary>
    public bool? BeepOnExit { get; init; }

    /// <summary>
    /// Whether to end the conference when the participant leaves. Can be: <c>true</c> or <c>false</c> and defaults to <c>false</c>.
    /// </summary>
    public bool? EndConferenceOnExit { get; init; }

    /// <summary>
    /// Whether the participant is coaching another call. Can be: <c>true</c> or <c>false</c>. If not present, defaults to <c>false</c> unless <c>call_sid_to_coach</c> is defined. If <c>true</c>, <c>call_sid_to_coach</c> must be defined.
    /// </summary>
    public bool? Coaching { get; init; }

    /// <summary>
    /// The SID of the participant who is being <c>coached</c>. The participant being coached is the only participant who can hear the participant who is <c>coaching</c>.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public string? CallSidToCoach { get; init; }
}
