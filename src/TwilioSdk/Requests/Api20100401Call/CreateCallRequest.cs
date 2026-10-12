using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Call;

/// <summary>
/// The inputs of the CreateCall operation.
/// </summary>
public sealed record CreateCallRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that will create the resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The phone number, SIP address, or client identifier to call.
    /// </summary>
    public required string To { get; init; }

    /// <summary>
    /// The phone number or client identifier to use as the caller id. If using a phone number, it must be a Twilio number or a Verified <see href="https://www.twilio.com/docs/voice/api/outgoing-caller-ids">outgoing caller id</see> for your account. If the <c>to</c> parameter is a phone number, <c>From</c> must also be a phone number.
    /// </summary>
    public required string From { get; init; }

    /// <summary>
    /// The HTTP method we should use when calling the <c>url</c> parameter's value. Can be: <c>GET</c> or <c>POST</c> and the default is <c>POST</c>. If an <c>application_sid</c> parameter is present, this parameter is ignored.
    /// </summary>
    public Method? Method { get; init; }

    /// <summary>
    /// The URL that we call using the <c>fallback_method</c> if an error occurs when requesting or executing the TwiML at <c>url</c>. If an <c>application_sid</c> parameter is present, this parameter is ignored.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? FallbackUrl { get; init; }

    /// <summary>
    /// The HTTP method that we should use to request the <c>fallback_url</c>. Can be: <c>GET</c> or <c>POST</c> and the default is <c>POST</c>. If an <c>application_sid</c> parameter is present, this parameter is ignored.
    /// </summary>
    public FallbackMethod? FallbackMethod { get; init; }

    /// <summary>
    /// The URL we should call using the <c>status_callback_method</c> to send status information to your application. If no <c>status_callback_event</c> is specified, we will send the <c>completed</c> status. If an <c>application_sid</c> parameter is present, this parameter is ignored. URLs must contain a valid hostname (underscores are not permitted).
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? StatusCallback { get; init; }

    /// <summary>
    /// The call progress events that we will send to the <c>status_callback</c> URL. Can be: <c>initiated</c>, <c>ringing</c>, <c>answered</c>, and <c>completed</c>. If no event is specified, we send the <c>completed</c> status. If you want to receive multiple events, specify each one in a separate <c>status_callback_event</c> parameter. See the code sample for <see href="https://www.twilio.com/docs/voice/api/call-resource?code-sample=code-create-a-call-resource-and-specify-a-statuscallbackevent&amp;code-sdk-version=json">monitoring call progress</see>. If an <c>application_sid</c> is present, this parameter is ignored.
    /// </summary>
    public IReadOnlyList<string>? StatusCallbackEvent { get; init; }

    /// <summary>
    /// The HTTP method we should use when calling the <c>status_callback</c> URL. Can be: <c>GET</c> or <c>POST</c> and the default is <c>POST</c>. If an <c>application_sid</c> parameter is present, this parameter is ignored.
    /// </summary>
    public StatusCallbackMethod8? StatusCallbackMethod { get; init; }

    /// <summary>
    /// The string of keys to dial after connecting to the number, with a maximum length of 32 digits. Valid digits in the string include any digit (<c>0</c>-<c>9</c>), '<c>A</c>', '<c>B</c>', '<c>C</c>', '<c>D</c>', '<c>#</c>', and '<c>*</c>'. You can also use '<c>w</c>' to insert a half-second pause and '<c>W</c>' to insert a one-second pause. For example, to pause for one second after connecting and then dial extension 1234 followed by the # key, set this parameter to <c>W1234#</c>. Be sure to URL-encode this string because the '<c>#</c>' character has special meaning in a URL. If both <c>SendDigits</c> and <c>MachineDetection</c> parameters are provided, then <c>MachineDetection</c> will be ignored.
    /// </summary>
    public string? SendDigits { get; init; }

    /// <summary>
    /// The integer number of seconds that we should allow the phone to ring before assuming there is no answer. The default is <c>60</c> seconds and the maximum is <c>600</c> seconds. For some call flows, we will add a 5-second buffer to the timeout value you provide. For this reason, a timeout value of 10 seconds could result in an actual timeout closer to 15 seconds. You can set this to a short time, such as <c>15</c> seconds, to hang up before reaching an answering machine or voicemail.
    /// </summary>
    public int? Timeout { get; init; }

    /// <summary>
    /// Whether to record the call. Can be <c>true</c> to record the phone call, or <c>false</c> to not. The default is <c>false</c>. The <c>recording_url</c> is sent to the <c>status_callback</c> URL.
    /// </summary>
    public bool? Record { get; init; }

    /// <summary>
    /// The number of channels in the final recording. Can be: <c>mono</c> or <c>dual</c>. The default is <c>mono</c>. <c>mono</c> records both legs of the call in a single channel of the recording file. <c>dual</c> records each leg to a separate channel of the recording file. The first channel of a dual-channel recording contains the parent call and the second channel contains the child call.
    /// </summary>
    public string? RecordingChannels { get; init; }

    /// <summary>
    /// The URL that we call when the recording is available to be accessed.
    /// </summary>
    public string? RecordingStatusCallback { get; init; }

    /// <summary>
    /// The HTTP method we should use when calling the <c>recording_status_callback</c> URL. Can be: <c>GET</c> or <c>POST</c> and the default is <c>POST</c>.
    /// </summary>
    public RecordingStatusCallbackMethod? RecordingStatusCallbackMethod { get; init; }

    /// <summary>
    /// The identifier of the configuration to be used when creating and processing the recording
    /// </summary>
    public string? RecordingConfigurationId { get; init; }

    /// <summary>
    /// The username used to authenticate the caller making a SIP call.
    /// </summary>
    public string? SipAuthUsername { get; init; }

    /// <summary>
    /// The password required to authenticate the user account specified in <c>sip_auth_username</c>.
    /// </summary>
    public string? SipAuthPassword { get; init; }

    /// <summary>
    /// Whether to detect if a human, answering machine, or fax has picked up the call. Can be: <c>Enable</c> or <c>DetectMessageEnd</c>. Use <c>Enable</c> if you would like us to return <c>AnsweredBy</c> as soon as the called party is identified. Use <c>DetectMessageEnd</c>, if you would like to leave a message on an answering machine. If <c>send_digits</c> is provided, this parameter is ignored. For more information, see <see href="https://www.twilio.com/docs/voice/answering-machine-detection">Answering Machine Detection</see>.
    /// </summary>
    public string? MachineDetection { get; init; }

    /// <summary>
    /// The number of seconds that we should attempt to detect an answering machine before timing out and sending a voice request with <c>AnsweredBy</c> of <c>unknown</c>. The default timeout is 30 seconds.
    /// </summary>
    public int? MachineDetectionTimeout { get; init; }

    /// <summary>
    /// The recording status events that will trigger calls to the URL specified in <c>recording_status_callback</c>. Can be: <c>in-progress</c>, <c>completed</c> and <c>absent</c>. Defaults to <c>completed</c>. Separate  multiple values with a space.
    /// </summary>
    public IReadOnlyList<string>? RecordingStatusCallbackEvent { get; init; }

    /// <summary>
    /// Whether to trim any leading and trailing silence from the recording. Can be: <c>trim-silence</c> or <c>do-not-trim</c> and the default is <c>trim-silence</c>.
    /// </summary>
    public string? Trim { get; init; }

    /// <summary>
    /// The phone number, SIP address, or Client identifier that made this call. Phone numbers are in <see href="https://wwnw.twilio.com/docs/glossary/what-e164">E.164 format</see> (e.g., +16175551212). SIP addresses are formatted as <c>name@company.com</c>.
    /// </summary>
    public string? CallerId { get; init; }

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
    /// Select whether to perform answering machine detection in the background. Default, blocks the execution of the call until Answering Machine Detection is completed. Can be: <c>true</c> or <c>false</c>.
    /// </summary>
    public string? AsyncAmd { get; init; }

    /// <summary>
    /// The URL that we should call using the <c>async_amd_status_callback_method</c> to notify customer application whether the call was answered by human, machine or fax.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? AsyncAmdStatusCallback { get; init; }

    /// <summary>
    /// The HTTP method we should use when calling the <c>async_amd_status_callback</c> URL. Can be: <c>GET</c> or <c>POST</c> and the default is <c>POST</c>.
    /// </summary>
    public AsyncAmdStatusCallbackMethod? AsyncAmdStatusCallbackMethod { get; init; }

    /// <summary>
    /// The SID of a BYOC (Bring Your Own Carrier) trunk to route this call with. Note that <c>byoc</c> is only meaningful when <c>to</c> is a phone number; it will otherwise be ignored. (Beta)
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BY[0-9a-fA-F]{32}$")]
    public string? Byoc { get; init; }

    /// <summary>
    /// The Reason for the outgoing call. Use it to specify the purpose of the call that is presented on the called party's phone. (Branded Calls Beta)
    /// </summary>
    public string? CallReason { get; init; }

    /// <summary>
    /// A token string needed to invoke a forwarded call. A call_token is generated when an incoming call is received on a Twilio number. Pass an incoming call's call_token value to a forwarded call via the call_token parameter when creating a new call. A forwarded call should bear the same CallerID of the original incoming call.
    /// </summary>
    public string? CallToken { get; init; }

    /// <summary>
    /// The audio track to record for the call. Can be: <c>inbound</c>, <c>outbound</c> or <c>both</c>. The default is <c>both</c>. <c>inbound</c> records the audio that is received by Twilio. <c>outbound</c> records the audio that is generated from Twilio. <c>both</c> records the audio that is received and generated by Twilio.
    /// </summary>
    public string? RecordingTrack { get; init; }

    /// <summary>
    /// The maximum duration of the call in seconds. Constraints depend on account and configuration.
    /// </summary>
    public int? TimeLimit { get; init; }

    /// <summary>
    /// The URL that we should use to deliver <c>push call notification</c>.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? ClientNotificationUrl { get; init; }

    /// <summary>
    /// The absolute URL that returns the TwiML instructions for the call. We will call this URL using the <c>method</c> when the call connects. For more information, see the <see href="https://www.twilio.com/docs/voice/make-calls#specify-a-url-parameter">Url Parameter</see> section in <see href="https://www.twilio.com/docs/voice/make-calls">Making Calls</see>.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? Url { get; init; }

    /// <summary>
    /// TwiML instructions for the call Twilio will use without fetching Twiml from url parameter. If both <c>twiml</c> and <c>url</c> are provided then <c>twiml</c> parameter will be ignored. Max 4000 characters.
    /// </summary>
    public string? Twiml { get; init; }

    /// <summary>
    /// The SID of the Application resource that will handle the call, if the call will be handled by an application.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AP[0-9a-fA-F]{32}$")]
    public string? ApplicationSid { get; init; }
}
