using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Participant;

/// <summary>
/// The inputs of the CreateParticipant operation.
/// </summary>
public sealed record CreateParticipantRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that will create the resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the participant's conference.
    /// </summary>
    public required string ConferenceSid { get; init; }

    /// <summary>
    /// The phone number, Client identifier, or username portion of SIP address that made this call. Phone numbers are in <see href="https://www.twilio.com/docs/glossary/what-e164">E.164</see> format (e.g., +16175551212). Client identifiers are formatted <c>client:name</c>. If using a phone number, it must be a Twilio number or a Verified <see href="https://www.twilio.com/docs/voice/api/outgoing-caller-ids">outgoing caller id</see> for your account. If the <c>to</c> parameter is a phone number, <c>from</c> must also be a phone number. If <c>to</c> is sip address, this value of <c>from</c> should be a username portion to be used to populate the P-Asserted-Identity header that is passed to the SIP endpoint.
    /// </summary>
    public required string From { get; init; }

    /// <summary>
    /// The phone number, SIP address, Client, TwiML App identifier that received this call. Phone numbers are in <see href="https://www.twilio.com/docs/glossary/what-e164">E.164</see> format (e.g., +16175551212). SIP addresses are formatted as <c>sip:name@company.com</c>. Client identifiers are formatted <c>client:name</c>. TwiML App identifiers are formatted <c>app:&lt;APP_SID&gt;</c>. <see href="https://www.twilio.com/docs/voice/api/conference-participant-resource#custom-parameters">Custom parameters</see> may also be specified.
    /// </summary>
    public required string To { get; init; }

    /// <summary>
    /// The URL we should call using the <c>status_callback_method</c> to send status information to your application.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? StatusCallback { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>status_callback</c>. Can be: <c>GET</c> and <c>POST</c> and defaults to <c>POST</c>.
    /// </summary>
    public StatusCallbackMethod16? StatusCallbackMethod { get; init; }

    /// <summary>
    /// The conference state changes that should generate a call to <c>status_callback</c>. Can be: <c>initiated</c>, <c>ringing</c>, <c>answered</c>, and <c>completed</c>. Separate multiple values with a space. The default value is <c>completed</c>.
    /// </summary>
    public IReadOnlyList<string>? StatusCallbackEvent { get; init; }

    /// <summary>
    /// A label for this participant. If one is supplied, it may subsequently be used to fetch, update or delete the participant.
    /// </summary>
    public string? Label { get; init; }

    /// <summary>
    /// The number of seconds that we should allow the phone to ring before assuming there is no answer. Can be an integer between <c>5</c> and <c>600</c>, inclusive. The default value is <c>60</c>. We always add a 5-second timeout buffer to outgoing calls, so  value of 10 would result in an actual timeout that was closer to 15 seconds.
    /// </summary>
    public int? Timeout { get; init; }

    /// <summary>
    /// Whether to record the participant and their conferences, including the time between conferences. Can be <c>true</c> or <c>false</c> and the default is <c>false</c>.
    /// </summary>
    public bool? Record { get; init; }

    /// <summary>
    /// Whether the agent is muted in the conference. Can be <c>true</c> or <c>false</c> and the default is <c>false</c>.
    /// </summary>
    public bool? Muted { get; init; }

    /// <summary>
    /// Whether to play a notification beep to the conference when the participant joins. Can be: <c>true</c>, <c>false</c>, <c>onEnter</c>, or <c>onExit</c>. The default value is <c>true</c>.
    /// </summary>
    public string? Beep { get; init; }

    /// <summary>
    /// Whether to start the conference when the participant joins, if it has not already started. Can be: <c>true</c> or <c>false</c> and the default is <c>true</c>. If <c>false</c> and the conference has not started, the participant is muted and hears background music until another participant starts the conference.
    /// </summary>
    public bool? StartConferenceOnEnter { get; init; }

    /// <summary>
    /// Whether to end the conference when the participant leaves. Can be: <c>true</c> or <c>false</c> and defaults to <c>false</c>.
    /// </summary>
    public bool? EndConferenceOnExit { get; init; }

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
    /// Whether to allow an agent to hear the state of the outbound call, including ringing or disconnect messages. Can be: <c>true</c> or <c>false</c> and defaults to <c>true</c>.
    /// </summary>
    public bool? EarlyMedia { get; init; }

    /// <summary>
    /// The maximum number of participants in the conference. Can be a positive integer from <c>2</c> to <c>250</c>. The default value is <c>250</c>.
    /// </summary>
    public int? MaxParticipants { get; init; }

    /// <summary>
    /// Whether to record the conference the participant is joining. Can be: <c>true</c>, <c>false</c>, <c>record-from-start</c>, and <c>do-not-record</c>. The default value is <c>false</c>.
    /// </summary>
    public string? ConferenceRecord { get; init; }

    /// <summary>
    /// Whether to trim leading and trailing silence from the conference recording. Can be: <c>trim-silence</c> or <c>do-not-trim</c> and defaults to <c>trim-silence</c>.
    /// </summary>
    public string? ConferenceTrim { get; init; }

    /// <summary>
    /// The URL we should call using the <c>conference_status_callback_method</c> when the conference events in <c>conference_status_callback_event</c> occur. Only the value set by the first participant to join the conference is used. Subsequent <c>conference_status_callback</c> values are ignored.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? ConferenceStatusCallback { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>conference_status_callback</c>. Can be: <c>GET</c> or <c>POST</c> and defaults to <c>POST</c>.
    /// </summary>
    public ConferenceStatusCallbackMethod? ConferenceStatusCallbackMethod { get; init; }

    /// <summary>
    /// The conference state changes that should generate a call to <c>conference_status_callback</c>. Can be: <c>start</c>, <c>end</c>, <c>join</c>, <c>leave</c>, <c>mute</c>, <c>hold</c>, <c>modify</c>, <c>speaker</c>, and <c>announcement</c>. Separate multiple values with a space. Defaults to <c>start end</c>.
    /// </summary>
    public IReadOnlyList<string>? ConferenceStatusCallbackEvent { get; init; }

    /// <summary>
    /// The recording channels for the final recording. Can be: <c>mono</c> or <c>dual</c> and the default is <c>mono</c>.
    /// </summary>
    public string? RecordingChannels { get; init; }

    /// <summary>
    /// The URL that we should call using the <c>recording_status_callback_method</c> when the recording status changes.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? RecordingStatusCallback { get; init; }

    /// <summary>
    /// The HTTP method we should use when we call <c>recording_status_callback</c>. Can be: <c>GET</c> or <c>POST</c> and defaults to <c>POST</c>.
    /// </summary>
    public RecordingStatusCallbackMethod2? RecordingStatusCallbackMethod { get; init; }

    /// <summary>
    /// The SIP username used for authentication.
    /// </summary>
    public string? SipAuthUsername { get; init; }

    /// <summary>
    /// The SIP password for authentication.
    /// </summary>
    public string? SipAuthPassword { get; init; }

    /// <summary>
    /// The <see href="https://support.twilio.com/hc/en-us/articles/223132167-How-global-low-latency-routing-and-region-selection-work-for-conferences-and-Client-calls">region</see> where we should mix the recorded audio. Can be:<c>us1</c>, <c>us2</c>, <c>ie1</c>, <c>de1</c>, <c>sg1</c>, <c>br1</c>, <c>au1</c>, or <c>jp1</c>.
    /// </summary>
    public string? Region { get; init; }

    /// <summary>
    /// The URL we should call using the <c>conference_recording_status_callback_method</c> when the conference recording is available.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? ConferenceRecordingStatusCallback { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>conference_recording_status_callback</c>. Can be: <c>GET</c> or <c>POST</c> and defaults to <c>POST</c>.
    /// </summary>
    public ConferenceRecordingStatusCallbackMethod? ConferenceRecordingStatusCallbackMethod { get; init; }

    /// <summary>
    /// The recording state changes that should generate a call to <c>recording_status_callback</c>. Can be: <c>started</c>, <c>in-progress</c>, <c>paused</c>, <c>resumed</c>, <c>stopped</c>, <c>completed</c>, <c>failed</c>, and <c>absent</c>. Separate multiple values with a space, ex: <c>'in-progress completed failed'</c>.
    /// </summary>
    public IReadOnlyList<string>? RecordingStatusCallbackEvent { get; init; }

    /// <summary>
    /// The conference recording state changes that generate a call to <c>conference_recording_status_callback</c>. Can be: <c>in-progress</c>, <c>completed</c>, <c>failed</c>, and <c>absent</c>. Separate multiple values with a space, ex: <c>'in-progress completed failed'</c>
    /// </summary>
    public IReadOnlyList<string>? ConferenceRecordingStatusCallbackEvent { get; init; }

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

    /// <summary>
    /// Jitter buffer size for the connecting participant. Twilio will use this setting to apply Jitter Buffer before participant's audio is mixed into the conference. Can be: <c>off</c>, <c>small</c>, <c>medium</c>, and <c>large</c>. Default to <c>large</c>.
    /// </summary>
    public string? JitterBufferSize { get; init; }

    /// <summary>
    /// The SID of a BYOC (Bring Your Own Carrier) trunk to route this call with. Note that <c>byoc</c> is only meaningful when <c>to</c> is a phone number; it will otherwise be ignored. (Beta)
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BY[0-9a-fA-F]{32}$")]
    public string? Byoc { get; init; }

    /// <summary>
    /// The phone number, Client identifier, or username portion of SIP address that made this call. Phone numbers are in <see href="https://www.twilio.com/docs/glossary/what-e164">E.164</see> format (e.g., +16175551212). Client identifiers are formatted <c>client:name</c>. If using a phone number, it must be a Twilio number or a Verified <see href="https://www.twilio.com/docs/voice/api/outgoing-caller-ids">outgoing caller id</see> for your account. If the <c>to</c> parameter is a phone number, <c>callerId</c> must also be a phone number. If <c>to</c> is sip address, this value of <c>callerId</c> should be a username portion to be used to populate the From header that is passed to the SIP endpoint.
    /// </summary>
    public string? CallerId { get; init; }

    /// <summary>
    /// The Reason for the outgoing call. Use it to specify the purpose of the call that is presented on the called party's phone. (Branded Calls Beta)
    /// </summary>
    public string? CallReason { get; init; }

    /// <summary>
    /// The audio track to record for the call. Can be: <c>inbound</c>, <c>outbound</c> or <c>both</c>. The default is <c>both</c>. <c>inbound</c> records the audio that is received by Twilio. <c>outbound</c> records the audio that is sent from Twilio. <c>both</c> records the audio that is received and sent by Twilio.
    /// </summary>
    public string? RecordingTrack { get; init; }

    /// <summary>
    /// The identifier of the configuration to be used when creating and processing the recording
    /// </summary>
    public string? RecordingConfigurationId { get; init; }

    /// <summary>
    /// The maximum duration of the call in seconds. Constraints depend on account and configuration.
    /// </summary>
    public int? TimeLimit { get; init; }

    /// <summary>
    /// Whether to detect if a human, answering machine, or fax has picked up the call. Can be: <c>Enable</c> or <c>DetectMessageEnd</c>. Use <c>Enable</c> if you would like us to return <c>AnsweredBy</c> as soon as the called party is identified. Use <c>DetectMessageEnd</c>, if you would like to leave a message on an answering machine. For more information, see <see href="https://www.twilio.com/docs/voice/answering-machine-detection">Answering Machine Detection</see>.
    /// </summary>
    public string? MachineDetection { get; init; }

    /// <summary>
    /// The number of seconds that we should attempt to detect an answering machine before timing out and sending a voice request with <c>AnsweredBy</c> of <c>unknown</c>. The default timeout is 30 seconds.
    /// </summary>
    public int? MachineDetectionTimeout { get; init; }

    /// <summary>
    /// The number of milliseconds that is used as the measuring stick for the length of the speech activity, where durations lower than this value will be interpreted as a human and longer than this value as a machine. Possible Values: 1000-6000. Default: 2400.
    /// </summary>
    public int? MachineDetectionSpeechThreshold { get; init; }

    /// <summary>
    /// The number of milliseconds of silence after speech activity at which point the speech activity is considered complete. Possible Values: 500-5000. Default: 1200.
    /// </summary>
    public int? MachineDetectionSpeechEndThreshold { get; init; }

    /// <summary>
    /// The number of milliseconds of initial silence after which an <c>unknown</c> AnsweredBy result will be returned. Possible Values: 2000-10000. Default: 5000.
    /// </summary>
    public int? MachineDetectionSilenceTimeout { get; init; }

    /// <summary>
    /// The URL that we should call using the <c>amd_status_callback_method</c> to notify customer application whether the call was answered by human, machine or fax.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? AmdStatusCallback { get; init; }

    /// <summary>
    /// The HTTP method we should use when calling the <c>amd_status_callback</c> URL. Can be: <c>GET</c> or <c>POST</c> and the default is <c>POST</c>.
    /// </summary>
    public AmdStatusCallbackMethod? AmdStatusCallbackMethod { get; init; }

    /// <summary>
    /// Whether to trim any leading and trailing silence from the participant recording. Can be: <c>trim-silence</c> or <c>do-not-trim</c> and the default is <c>trim-silence</c>.
    /// </summary>
    public string? Trim { get; init; }

    /// <summary>
    /// A token string needed to invoke a forwarded call. A call_token is generated when an incoming call is received on a Twilio number. Pass an incoming call's call_token value to a forwarded call via the call_token parameter when creating a new call. A forwarded call should bear the same CallerID of the original incoming call.
    /// </summary>
    public string? CallToken { get; init; }

    /// <summary>
    /// The URL that we should use to deliver <c>push call notification</c>.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? ClientNotificationUrl { get; init; }

    /// <summary>
    /// The name that populates the display name in the From header. Must be between 2 and 255 characters. Only applicable for calls to sip address.
    /// </summary>
    public string? CallerDisplayName { get; init; }
}
